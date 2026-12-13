import fs from 'node:fs';
import { pathToFileURL } from 'node:url';

export function changeType(body) {
  if (!body.trim()) return 'outros'; // Push direto sem PR associado.
  const selected = [...body.matchAll(/^\s*-\s*\[[xX]\]\s*`?(novo-marco|nova-feature|bug-fix|outros)`?(?=\s|$)/gm)]
    .map(match => match[1]);
  if (selected.length !== 1) throw new Error('Selecione exatamente um tipo de mudança no PR.');
  return selected[0];
}

if (process.argv[1] && import.meta.url === pathToFileURL(process.argv[1]).href) {
  try { console.log(changeType(fs.readFileSync(process.argv[2], 'utf8'))); }
  catch (error) { console.error(error.message); process.exitCode = 1; }
}
