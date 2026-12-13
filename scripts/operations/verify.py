#!/usr/bin/env python3
"""Confirma ingestão OTLP e ausência de um marcador sintético da query string."""
import argparse
import base64
import json
import pathlib
import time
import urllib.parse
import urllib.request
import uuid

parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument('--backend', default='http://127.0.0.1:5000')
parser.add_argument('--output', default='artifacts/performance/telemetry-summary.json')
args = parser.parse_args()
probe_url = urllib.parse.urlsplit(args.backend)
if probe_url.scheme != 'http' or probe_url.hostname not in ('localhost', '127.0.0.1', '::1'):
    raise SystemExit('A verificação aceita somente o backend no loopback.')

values = dict(line.split('=', 1) for line in pathlib.Path('.operations/runtime.env')
              .read_text().splitlines() if '=' in line)
auth = base64.b64encode((values['ZO_ROOT_USER_EMAIL'] + ':' +
                        values['ZO_ROOT_USER_PASSWORD']).encode()).decode()


def request(path, data=None):
    req = urllib.request.Request('http://127.0.0.1:5080/api/default/' + path,
        headers={'Authorization': 'Basic ' + auth, 'Content-Type': 'application/json'},
        data=None if data is None else json.dumps(data).encode())
    with urllib.request.urlopen(req, timeout=15) as response:
        return json.load(response)


probe_time = int(time.time() * 1e6)
marker = 'qa_private_' + uuid.uuid4().hex
urllib.request.urlopen(args.backend.rstrip('/') + '/health?telemetry_probe=' + marker, timeout=15).close()
summary = {}
for attempt in range(5):
    time.sleep(6)
    for signal in ('logs', 'traces'):
        query = {'query': {'sql': 'SELECT * FROM "default" ORDER BY _timestamp DESC',
            'start_time': probe_time, 'end_time': int(time.time() * 1e6), 'from': 0, 'size': 100}}
        samples = request('_search?type=' + signal, query)['hits']
        if marker in json.dumps(samples):
            raise SystemExit('Falha: query string apareceu na telemetria ' + signal)
        if any(sample['_timestamp'] >= probe_time for sample in samples):
            summary[signal] = {'probe_ingested': True, 'private_marker_found': False}
    if len(summary) == 2:
        break
if len(summary) != 2:
    raise SystemExit('Não foi comprovada ingestão recente de logs e traces em 30 segundos.')

query = {'query': {'sql': 'SELECT COUNT(*) as count FROM "http_server_request_duration_count"',
    'start_time': probe_time - 600000000, 'end_time': int(time.time() * 1e6), 'from': 0, 'size': 1}}
count = request('_search?type=metrics', query)['hits'][0]['count']
if count <= 0:
    raise SystemExit('Métricas HTTP não encontradas.')
summary['metrics'] = {'records': count}
destination = pathlib.Path(args.output)
destination.parent.mkdir(parents=True, exist_ok=True)
destination.write_text(json.dumps(summary, indent=2))
print(json.dumps(summary))
