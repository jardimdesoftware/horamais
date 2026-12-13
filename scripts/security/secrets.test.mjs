import { test } from 'node:test';
import assert from 'node:assert/strict';
import { containsPrivateMaterial } from './secrets.mjs';

test('bloqueia chaves privadas PEM e JWK sem emitir seu conteúdo', () => {
  assert.equal(containsPrivateMaterial('-----BEGIN PRIVATE KEY-----\nfixture\n-----END PRIVATE KEY-----'), true);
  assert.equal(containsPrivateMaterial(JSON.stringify({ kty: 'RSA', n: 'public', e: 'AQAB', d: 'fixture-private' })), true);
  assert.equal(containsPrivateMaterial(JSON.stringify({ kty: 'oct', k: 'fixture-symmetric' })), true);
});

test('permite chaves públicas, configuração, texto e JSON nulo', () => {
  for (const text of ['-----BEGIN PUBLIC KEY-----\nfixture', '{"kty":"RSA","n":"public","e":"AQAB"}', 'null', 'texto', '{"endpoint":"http://localhost"}'])
    assert.equal(containsPrivateMaterial(text), false);
});
