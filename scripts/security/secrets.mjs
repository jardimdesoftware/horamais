import { execFileSync } from 'node:child_process';
import { readFileSync } from 'node:fs';
import { pathToFileURL } from 'node:url';
import { resolve } from 'node:path';

export function containsPrivateMaterial(text) {
  if (/^-----BEGIN (?:RSA |EC |OPENSSH )?PRIVATE KEY-----/m.test(text)) return true;
  try {
    const value = JSON.parse(text);
    return Boolean(value && value.kty && (value.d || value.p || value.q || value.k));
  } catch { return false; }
}

export function isPrivateStatePath(path) {
  const name = path.split('/').at(-1);
  return /nginx\/certbot\/certbot-data\//.test(path) || name === '.env' ||
    (name.startsWith('.env.') && name !== '.env.example');
}

if (process.argv[1] && import.meta.url === pathToFileURL(resolve(process.argv[1])).href) {
  const paths = execFileSync('git', ['ls-files', '-z'], { encoding: 'utf8' }).split('\0').filter(Boolean);
  const findings = paths.filter(path => {
    if (isPrivateStatePath(path)) return true;
    try { return containsPrivateMaterial(readFileSync(path, 'utf8')); }
    catch { throw new Error(`Não foi possível verificar o arquivo versionado: ${path}`); }
  });
  if (findings.length) {
    console.error('Material privado em arquivos versionados:');
    for (const path of findings) console.error(path);
    process.exitCode = 1;
  } else console.log('Nenhum material privado conhecido em arquivos versionados.');
}
