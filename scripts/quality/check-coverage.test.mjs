import { test } from 'node:test';
import assert from 'node:assert/strict';
import { evaluateCoverage } from './check-coverage.mjs';

function report(coveredlines = 900, coverablelines = 1000) {
  return {
    summary: { coveredlines, coverablelines, coveredbranches: 45, totalbranches: 100, linecoverage: 100 },
    coverage: { assemblies: ['Back.API', 'Back.Application', 'Back.Domain', 'Back.Infrastructure'].map(name => ({ name })) }
  };
}

test('aceita exatamente 90% e publica branches separadamente', () => {
  const result = evaluateCoverage(report());
  assert.equal(result.passed, true);
  assert.equal(result.linePercent, 90);
  assert.equal(result.branchPercent, 45);
});

test('não arredonda cobertura abaixo de 90% nem confia no percentual informado', () => {
  assert.equal(evaluateCoverage(report(89999, 100000)).passed, false);
  assert.equal(evaluateCoverage(report(901, 1000)).passed, true);
});

test('recusa relatórios vazios, sem instrumentação ou com contagens impossíveis', () => {
  for (const input of [null, {}, report(0, 0), report(-1), report(1001), report(1.5)])
    assert.throws(() => evaluateCoverage(input));
});

test('recusa relatório parcial que omita uma camada do backend', () => {
  const partial = report();
  partial.coverage.assemblies = partial.coverage.assemblies.filter(item => item.name !== 'Back.Infrastructure');
  assert.throws(() => evaluateCoverage(partial), /quatro camadas/);
});
