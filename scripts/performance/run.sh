#!/usr/bin/env bash
set -Eeuo pipefail
cd "$(dirname "$0")/../.."
umask 077
mkdir -p artifacts/performance
export DAST_PASSWORD="Qa1!$(openssl rand -hex 20)"
export DAST_JWT_KEY="$(openssl rand -hex 32)"
compose=(docker compose -p horamais-performance -f docker-compose.security.yml -f docker-compose.performance.yml)
cleanup() { "${compose[@]}" down --volumes --remove-orphans; }
trap cleanup EXIT
"${compose[@]}" up -d --build db storage mail backend
for i in {1..90}; do
  if curl -fsS http://127.0.0.1:15010/health >/dev/null 2>&1; then break; fi
  sleep 2
done
curl -fsS http://127.0.0.1:15010/health >/dev/null
docker run --rm --user "$(id -u):$(id -g)" --add-host=host.docker.internal:host-gateway \
  -e DAST_PASSWORD -v "$PWD/scripts/performance:/scripts:ro" \
  -v "$PWD/artifacts/performance:/results" grafana/k6:2.4.0 \
  run --summary-export=/results/summary.json /scripts/read-api.js
