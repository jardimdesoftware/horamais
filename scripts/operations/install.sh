#!/usr/bin/env bash
set -Eeuo pipefail
root=$(cd "${1:-.}" && pwd)
cd "$root"
umask 077
mkdir -p .operations
if [[ ! -f .operations/runtime.env ]]; then
  python3 - <<'PY'
import base64, os, pathlib, secrets
root = pathlib.Path('.operations')
email = 'admin@horamais.local'
password = 'Oo1!' + secrets.token_hex(24)
(root/'portainer-password').write_text('Pt1!' + secrets.token_hex(24))
auth = base64.b64encode((email+':'+password).encode()).decode()
(root/'runtime.env').write_text('ZO_ROOT_USER_EMAIL='+email+'\nZO_ROOT_USER_PASSWORD='+password+
    '\nPORTAINER_PASSWORD_FILE='+str((root/'portainer-password').resolve())+
    '\nAPP_DOCKER_NETWORK='+os.environ.get('APP_DOCKER_NETWORK', 'horamais_rede-back')+'\n')
(root/'telemetry.env').write_text('OTEL_EXPORTER_OTLP_ENDPOINT=http://openobserve:5080/api/default\n'+
    'OTEL_EXPORTER_OTLP_HEADERS=Authorization=Basic '+auth+'\n')
PY
fi
chmod 600 .operations/runtime.env .operations/telemetry.env .operations/portainer-password
docker compose -p horamais-operations --env-file .operations/runtime.env \
  -f docker-compose.operations.yml up -d
echo 'Operação instalada. Credenciais somente em .operations/ (permissão 600).'
echo 'Acesso por túnel SSH: 5080 (OpenObserve) e 9000 (Portainer).'
echo 'Para habilitar telemetria na aplicação, incorpore .operations/telemetry.env no .env e recrie o backend com as imagens aprovadas.'
