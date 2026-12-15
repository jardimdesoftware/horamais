import { readFileSync } from 'node:fs';
import { resolve } from 'node:path';
import { pathToFileURL } from 'node:url';

const requiredAssemblies = ['Back.API', 'Back.Application', 'Back.Domain', 'Back.Infrastructure'];
export const minimumLineCoverage = 90;

export function evaluateCoverage(report) {
  const summary = report?.summary;
  const assemblies = report?.coverage?.assemblies?.map(item => item.name);
  if (!assemblies || requiredAssemblies.some(name => !assemblies.includes(name)))
    throw new Error('Relatório incompleto: são necessárias as quatro camadas do backend.');

  for (const [covered, total] of [['coveredlines', 'coverablelines'], ['coveredbranches', 'totalbranches']]) {
    if (!Number.isInteger(summary?.[covered]) || !Number.isInteger(summary?.[total]) ||
        summary[total] <= 0 || summary[covered] < 0 || summary[covered] > summary[total])
      throw new Error('Contagens de cobertura ausentes ou inválidas.');
  }
  const linePercent = summary.coveredlines / summary.coverablelines * 100;
  const branchPercent = summary.coveredbranches / summary.totalbranches * 100;
  return {
    passed: summary.coveredlines * 100 >= summary.coverablelines * minimumLineCoverage,
    linePercent, branchPercent,
    coveredLines: summary.coveredlines, totalLines: summary.coverablelines,
    coveredBranches: summary.coveredbranches, totalBranches: summary.totalbranches
  };
}

if (process.argv[1] && import.meta.url === pathToFileURL(resolve(process.argv[1])).href) {
  try {
    if (!process.argv[2]) throw new Error('Informe o Summary.json combinado pelo ReportGenerator.');
    const result = evaluateCoverage(JSON.parse(readFileSync(process.argv[2], 'utf8')));
    console.log(`Backend: linhas ${result.linePercent.toFixed(2)}% (${result.coveredLines}/${result.totalLines}); branches ${result.branchPercent.toFixed(2)}% (${result.coveredBranches}/${result.totalBranches}).`);
    if (!result.passed) throw new Error(`Cobertura de linhas abaixo da meta obrigatória de ${minimumLineCoverage}%.`);
  } catch (error) {
    console.error(error.message);
    process.exitCode = 1;
  }
}
