import http from 'k6/http';
import { check, sleep } from 'k6';

// O ensaio usa apenas a API descartável criada por run.sh.
const base = __ENV.BASE_URL || 'http://host.docker.internal:15010';
if (!/^http:\/\/(host\.docker\.internal|localhost|127\.0\.0\.1|backend):\d+$/.test(base)) {
  throw new Error('Use a stack descartável local, sem dados de produção.');
}

export const options = {
  stages: [
    { duration: '10s', target: 5 },
    { duration: '30s', target: 5 },
    { duration: '10s', target: 0 }
  ],
  thresholds: {
    http_req_failed: ['rate<0.01'],
    http_req_duration: ['p(95)<500'],
    checks: ['rate==1']
  },
  summaryTrendStats: ['avg', 'min', 'med', 'max', 'p(90)', 'p(95)', 'p(99)']
};

export function setup() {
  const response = http.post(`${base}/api/Auth/login`, JSON.stringify({
    email: 'admin@dast.invalid', senha: __ENV.DAST_PASSWORD
  }), { headers: { 'Content-Type': 'application/json' }, tags: { name: 'login-setup' } });
  if (response.status !== 200 || !response.json('token')) throw new Error('Login sintético falhou.');
  return { token: response.json('token') };
}

export default function ({ token }) {
  const headers = { Authorization: `Bearer ${token}` };
  for (const path of ['/health', '/api/Campus', '/api/Curso', '/api/Atividade']) {
    const response = http.get(`${base}${path}`, { headers, tags: { name: path } });
    check(response, { [`${path}: 200`]: r => r.status === 200 });
  }
  sleep(0.3);
}
