const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const ts = require('typescript');

const exported = {};
vm.runInNewContext(
  ts.transpileModule(
    fs.readFileSync(path.join(__dirname, '../src/lib/calendarDate.ts'), 'utf8'),
    { compilerOptions: { module: ts.ModuleKind.CommonJS } }
  ).outputText,
  { exports: exported }
);

test.each([
  ['2026-11-20', '20/11/2026'],
  ['2026-11-20T00:00:00Z', '20/11/2026'],
  ['2026-11-20T00:00:00-03:00', '20/11/2026'],
  ['2028-02-29T00:00:00Z', '29/02/2028'],
  ['2026-02-29', 'Data indisponível'],
  ['2026-04-31', 'Data indisponível'],
  ['2026-13-01', 'Data indisponível'],
  ['2026-11-20invalido', 'Data indisponível'],
  [null, 'Data indisponível'],
  ['', 'Data indisponível']
])('formata o dia acadêmico %s como %s', (input, expected) => {
  expect(exported.formatCalendarDate(input)).toBe(expected);
});

test('resume períodos de um dia e preserva os dias de início e fim', () => {
  expect(
    exported.formatCalendarDateRange('2026-11-20', '2026-11-20T00:00:00Z')
  ).toBe('20/11/2026');
  expect(exported.formatCalendarDateRange('2026-11-20', '2026-11-21')).toBe(
    '20/11/2026 a 21/11/2026'
  );
});
