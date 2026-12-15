# Proteção da main e homepage

A política revisável está em
[`scripts/repository/main-protection.json`](../scripts/repository/main-protection.json).
Exige branch atualizada, checagem de material privado, cobertura backend de 90%
e análises dos três idiomas. Bloqueia force-push e exclusão, aplica as regras
também a administradores e exige conversas resolvidas. PRs são exigidas;
aprovações humanas adicionais não são obrigatórias nessa política.

O check de cobertura roda em todos os PRs, inclusive documentais, para não
deixar uma verificação obrigatória ausente. Workflows de imagem continuam
ignorando alterações somente na documentação.

A API do GitHub requer permissão administrativa para
[alterar a proteção](https://docs.github.com/en/rest/branches/branch-protection#update-branch-protection).
A conta MarceloDChagas disponível nesta sessão possui WRITE. Autorizar uma
mudança no chat não altera essa permissão no GitHub.

Para conferir sem modificar:

```powershell
./scripts/repository/configure.ps1 -CheckOnly
```

Após a incorporação e aprovação dos checks, uma conta já autenticada com ADMIN
pode aplicar a política e corrigir o homepage para `https://horamais.me`:

```powershell
./scripts/repository/configure.ps1
```

O script verifica a permissão antes de alterar, confirma o resultado e recusa
substituir uma proteção preexistente sem revisão. Não pede nem registra tokens.
