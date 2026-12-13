import test from 'node:test';
import assert from 'node:assert/strict';
import { changeType } from './change-type.mjs';

test('push direto mantém incremento de correção', () => assert.equal(changeType(''), 'outros'));
for (const type of ['novo-marco', 'nova-feature', 'bug-fix', 'outros']) {
  test(`respeita tipo ${type} do PR associado ao commit`, () =>
    assert.equal(changeType(`Descrição\n- [X] \`${type}\` — alteração\n- [ ] outros`), type));
}
test('recusa tipo ausente ou ambíguo em PR', () => {
  assert.throws(() => changeType('Descrição sem opção marcada'));
  assert.throws(() => changeType('- [x] bug-fix\n- [x] nova-feature'));
});
