# Auditoria de releases e imagens — 13–14/12/2026

Verificação por `gh api .../releases`, tags Git e `docker buildx imagetools
inspect`, incluindo o campo de revisão de cada plataforma. Datas do CHANGELOG
usam America/Sao_Paulo. A existência de uma release não garante correspondência
com as imagens; os resultados abaixo registram o estado observado.

| Release | Commit Git | Revisão backend | Revisão frontend | Resultado |
|---|---|---|---|---|
| [1.0.24](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.24) | `7174112a` | 7174112a | 7174112a | Ambas conferem (AMD64/ARM64); implantação e telemetria verificadas na VM |
| [1.0.23](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.23) | `74e46433` | 74e46433 | 74e46433 | Ambas conferem (AMD64/ARM64); implantação e telemetria verificadas na VM |
| [1.0.22](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.22) | `eb96a6c2` | eb96a6c2 | eb96a6c2 | Ambas conferem (AMD64/ARM64); revisão implantada na VM |
| [1.0.21](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.21) | `60fcf5ba` | d1ff3117 | d1ff3117 | Divergência de revisão |
| [1.0.20](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.20) | `d1ff3117` | 510beed2 | 510beed2 | Divergência de revisão |
| [1.0.19](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.19) | `82ac4e23` | 82ac4e23 | 82ac4e23 | Ambas conferem (AMD64/ARM64) |
| [1.0.18](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.18) | `13b7cca0` | 13b7cca0 | 13b7cca0 | Ambas conferem (AMD64/ARM64) |
| [1.0.17](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.17) | `97f1f9a6` | 97f1f9a6 | 97f1f9a6 | Ambas conferem (AMD64/ARM64) |
| [1.0.16](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.16) | `93026ca2` | 93026ca2 | 93026ca2 | Ambas conferem (AMD64/ARM64) |
| [1.0.15](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.15) | `445fc46c` | 445fc46c | 445fc46c | Ambas conferem (AMD64/ARM64) |
| [1.0.14](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.14) | `d809b161` | indisponível | d809b161 | Lacuna histórica |
| [1.0.13](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.13) | `e8b99820` | e8b99820 | e8b99820 | Ambas conferem (AMD64/ARM64) |
| [1.0.12](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.12) | `e4d6ba29` | e4d6ba29 | e4d6ba29 | Ambas conferem (AMD64/ARM64) |
| [1.0.11](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.11) | `2367fa3f` | 2367fa3f | 2367fa3f | Ambas conferem (AMD64/ARM64) |
| [1.0.10](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.10) | `9404c1c8` | 9404c1c8 | 9404c1c8 | Ambas conferem (AMD64/ARM64) |
| [1.0.9](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.9) | `283b043d` | 283b043d | 283b043d | Ambas conferem (AMD64/ARM64) |
| [1.0.8](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.8) | `293c2dea` | 293c2dea | 293c2dea | Ambas conferem (AMD64/ARM64) |
| [1.0.7](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.7) | `6016c57f` | 6016c57f | indisponível | Lacuna histórica |

## Resultado e remediação

As [evidências da 1.0.24](evidencias/publicacao-1.0.24.json) identificam os
workflows aprovados, as revisões por plataforma e os digests implantados.

As imagens 1.0.20 apontam para a PR #554, enquanto a tag Git também inclui #555.
As imagens 1.0.21 apontam para #555; a tag Git já inclui #557/#558. As notas
automáticas avançaram além do conteúdo efetivamente construído porque os dois
workflows publicavam após eventos duplicados e criavam a tag usando a main
vigente no fim do build. A PR #559 remove o evento de PR fechada e vincula
`target_commitish` ao SHA construído. O deploy continua exigindo imagens dos
dois componentes para a mesma revisão, impedindo a troca por pares divergentes.

Não foram regravadas tags nem imagens históricas. Frontend 1.0.7 e backend
1.0.14 não foram localizados. Reconstruir código antigo com imagens-base e
dependências atuais não reproduz o artefato original. Use uma revisão atual
aprovada no CI para implantações; não use estas versões como rollback sem validá-las.

As tags antigas com prefixo `v` foram preservadas conforme CONTRIBUTING.md.
Esta tabela não afirma que imagens históricas estejam livres de vulnerabilidades
hoje; registra plataformas e revisão, sem repetir o scan de cada imagem antiga.
