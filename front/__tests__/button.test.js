const React = require('react');
const { renderToStaticMarkup } = require('react-dom/server');

const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const ts = require('typescript');

const exportsObject = {};
const source = ts.transpileModule(
  fs.readFileSync(
    path.join(__dirname, '../src/components/ui/button.tsx'),
    'utf8'
  ),
  {
    compilerOptions: {
      module: ts.ModuleKind.CommonJS,
      jsx: ts.JsxEmit.ReactJSX,
      esModuleInterop: true
    }
  }
).outputText;

vm.runInNewContext(source, {
  exports: exportsObject,
  require: (id) => {
    if (id === '@/lib/utils') {
      return { cn: (...classes) => classes.filter(Boolean).join(' ') };
    }
    if (id === '@fortawesome/react-fontawesome') {
      return {
        FontAwesomeIcon: () =>
          React.createElement('svg', { 'aria-hidden': true })
      };
    }
    return require(id);
  }
});

const { Button } = exportsObject;

test('renderiza o link de atribuição de coordenador como um único elemento', () => {
  const markup = renderToStaticMarkup(
    React.createElement(
      Button,
      { asChild: true, className: 'course-action' },
      React.createElement(
        'a',
        { href: '/usuarios?cursoId=curso-teste' },
        'Atribuir coordenador'
      )
    )
  );

  expect(markup).toMatch(/^<a /);
  expect(markup).toContain('href="/usuarios?cursoId=curso-teste"');
  expect(markup).toContain('course-action');
  expect(markup).toContain('Atribuir coordenador</a>');
  expect(markup).not.toContain('<button');
});

test('mantém o ícone dentro do link quando asChild está ativo', () => {
  const markup = renderToStaticMarkup(
    React.createElement(
      Button,
      { asChild: true, icon: {} },
      React.createElement('a', { href: '/usuarios' }, 'Pessoas e acesso')
    )
  );

  expect(markup).toMatch(/^<a /);
  expect(markup).toContain('<svg');
  expect(markup).toContain('Pessoas e acesso</a>');
});

test('preserva o botão comum com ícone e texto', () => {
  const markup = renderToStaticMarkup(
    React.createElement(Button, { type: 'submit', icon: {} }, 'Salvar')
  );

  expect(markup).toMatch(/^<button /);
  expect(markup).toContain('type="submit"');
  expect(markup).toContain('<svg');
  expect(markup).toContain('Salvar</button>');
});
