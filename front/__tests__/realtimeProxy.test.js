const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const ts = require('typescript');

const source = ts.transpileModule(
  fs.readFileSync(
    path.join(__dirname, '../src/app/api/[...path]/route.ts'),
    'utf8'
  ),
  { compilerOptions: { module: ts.ModuleKind.CommonJS } }
).outputText;

let route;
let session;
let upstream;
beforeEach(() => {
  session = jest
    .fn()
    .mockResolvedValue({ accessToken: 'private-session-token' });
  upstream = jest.fn().mockResolvedValue(
    new Response('{"connectionId":"fixture"}', {
      headers: { 'Content-Type': 'application/json' }
    })
  );
  const exports = {};
  vm.runInNewContext(source, {
    exports,
    URL,
    Headers,
    Response,
    fetch: upstream,
    process: {
      env: {
        INTERNAL_API_URL: 'http://backend.internal:5000/api',
        NEXTAUTH_SECRET: 'fixture-secret'
      }
    },
    require: (id) => {
      if (id === 'next-auth/jwt') return { getToken: session };
      throw new Error(`Import inesperado: ${id}`);
    }
  });
  route = exports;
});

function context(...path) {
  return { params: Promise.resolve({ path }) };
}

test('negocia o hub pelo BFF e usa somente o token da sessão HttpOnly', async () => {
  const response = await route.POST(
    new Request(
      'https://horamais.test/api/realtime/turma/negotiate?negotiateVersion=1',
      {
        method: 'POST',
        headers: { authorization: 'Bearer forged', cookie: 'session=fixture' }
      }
    ),
    context('realtime', 'turma', 'negotiate')
  );
  const [target, options] = upstream.mock.calls[0];
  expect(target.href).toBe(
    'http://backend.internal:5000/hubs/turma/negotiate?negotiateVersion=1'
  );
  expect(options.headers.get('authorization')).toBe(
    'Bearer private-session-token'
  );
  expect(options.headers.has('cookie')).toBe(false);
  expect(await response.text()).not.toContain('private-session-token');
});

test('cada poll encaminha a sessão e propaga o cancelamento do navegador', async () => {
  const request = new Request(
    'https://horamais.test/api/realtime/certificado?id=connection-fixture'
  );
  await route.GET(request, context('realtime', 'certificado'));
  const [target, options] = upstream.mock.calls[0];
  expect(target.href).toBe(
    'http://backend.internal:5000/hubs/certificado?id=connection-fixture'
  );
  expect(options.signal).toBe(request.signal);
  expect(options.cache).toBe('no-store');
  expect(session).toHaveBeenCalledTimes(1);
});

test('sem sessão, bearer fornecido pelo cliente não concede acesso ao hub', async () => {
  session.mockResolvedValue(null);
  const response = await route.GET(
    new Request('https://horamais.test/api/realtime/turma', {
      headers: { authorization: 'Bearer forged' }
    }),
    context('realtime', 'turma')
  );
  expect(response.status).toBe(401);
  expect(upstream).not.toHaveBeenCalled();
});

test.each([
  ['realtime'],
  ['realtime', 'usuarios'],
  ['realtime', 'turma', 'administracao'],
  ['realtime', 'certificado', 'negotiate', 'extra']
])(
  'não encaminha caminhos fora dos dois hubs: %s/%s/%s',
  async (...segments) => {
    const response = await route.GET(
      new Request('https://horamais.test/api/realtime/invalid'),
      context(...segments)
    );
    expect(response.status).toBe(404);
    expect(upstream).not.toHaveBeenCalled();
  }
);

test('preserva DELETE 204 sem corpo, tanto no hub quanto na API existente', async () => {
  for (const segments of [
    ['realtime', 'turma'],
    ['curso', 'fixture-id']
  ]) {
    upstream.mockResolvedValueOnce(new Response(null, { status: 204 }));
    const response = await route.DELETE(
      new Request('https://horamais.test/api/' + segments.join('/'), {
        method: 'DELETE'
      }),
      context(...segments)
    );
    expect(response.status).toBe(204);
    expect(await response.text()).toBe('');
  }
});
