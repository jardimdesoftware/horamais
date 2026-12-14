import { test } from 'node:test';
import assert from 'node:assert/strict';
import { containsPrivateMaterial, isPrivateStatePath } from './secrets.mjs';
import { execFileSync, spawnSync } from 'node:child_process';
import { mkdtempSync, realpathSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { basename, dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

test('bloqueia chaves privadas PEM e JWK sem emitir seu conteúdo', () => {
  assert.equal(containsPrivateMaterial('-----BEGIN PRIVATE KEY-----\nfixture\n-----END PRIVATE KEY-----'), true);
  assert.equal(containsPrivateMaterial(JSON.stringify({ kty: 'RSA', n: 'public', e: 'AQAB', d: 'fixture-private' })), true);
  assert.equal(containsPrivateMaterial(JSON.stringify({ kty: 'oct', k: 'fixture-symmetric' })), true);
});

test('permite chaves públicas, configuração, texto e JSON nulo', () => {
  for (const text of ['-----BEGIN PUBLIC KEY-----\nfixture', '{"kty":"RSA","n":"public","e":"AQAB"}', 'null', 'texto', '{"endpoint":"http://localhost"}'])
    assert.equal(containsPrivateMaterial(text), false);
});

test('distingue estado privado de modelos públicos de ambiente', () => {
  for (const path of ['.env', 'front/.env.local', 'back/.env.production', 'nginx/certbot/certbot-data/accounts/state.json'])
    assert.equal(isPrivateStatePath(path), true);
  for (const path of ['.env.example', 'front/.env.example', 'front/next-env.d.ts', 'docs/environment.md'])
    assert.equal(isPrivateStatePath(path), false);
});

test('CLI bloqueia ambiente forçado no índice sem publicar conteúdo e permite modelo', t => {
  const parent = realpathSync(tmpdir());
  const dir = mkdtempSync(join(parent, 'horamais-secrets-'));
  t.after(() => {
    const target = realpathSync(dir);
    assert.equal(dirname(target), parent);
    assert.ok(basename(target).startsWith('horamais-secrets-'));
    rmSync(target, { recursive: true, force: true });
  });
  execFileSync('git', ['init', '--quiet'], { cwd: dir });
  const privateValue = 'SMTP_PASSWORD=do-not-publish-fixture';
  writeFileSync(join(dir, '.env'), privateValue);
  writeFileSync(join(dir, '.env.example'), 'PUBLIC_SETTING=fixture');
  execFileSync('git', ['add', '--force', '.env', '.env.example'], { cwd: dir });
  const script = fileURLToPath(new URL('./secrets.mjs', import.meta.url));
  const blocked = spawnSync(process.execPath, [script], { cwd: dir, encoding: 'utf8' });
  assert.equal(blocked.status, 1);
  assert.match(blocked.stderr, /\.env/);
  assert.ok(!(blocked.stdout + blocked.stderr).includes(privateValue));
  execFileSync('git', ['rm', '--cached', '--quiet', '.env'], { cwd: dir });
  const allowed = spawnSync(process.execPath, [script], { cwd: dir, encoding: 'utf8' });
  assert.equal(allowed.status, 0);
});
