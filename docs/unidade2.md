# Correções da Unidade 2 — 14/12/2026

O relatório do professor foi publicado em 10/12/2026 no canal do projeto.
O acompanhamento permanece na [issue #556](https://github.com/jardimdesoftware/horamais/issues/556).
A apresentação está prevista para 17/12/2026. A impressão unificada dos
pitch-decks é uma sugestão da disciplina, que depende da organização dos grupos.

## Evidências confirmadas

| Item | Evidência | Situação |
|---|---|---|
| Dependências | PRs [#554](https://github.com/jardimdesoftware/horamais/pull/554), [#555](https://github.com/jardimdesoftware/horamais/pull/555) e [#557](https://github.com/jardimdesoftware/horamais/pull/557); testes e scanners aprovados | Incorporadas |
| PR sobreposta | [#553](https://github.com/jardimdesoftware/horamais/pull/553) substituída pela atualização consolidada | Fechada |
| Branches | 23 branches locais antigas removidas; branches remotas concluídas e de PRs resolvidas removidas separadamente | Duas versões antigas preservadas em referências locais de recuperação; worktree ativo mantido |
| ACME | [#558](https://github.com/jardimdesoftware/horamais/pull/558), [procedimento](seguranca-acme.md); conta exposta desativada, conta atual diferente e HTTPS 200 | Credencial invalidada; histórico compartilhado preservado |
| Backend | 133 testes da revisão `d1ff311` passaram contra PostgreSQL real | Executado localmente em Docker |
| Cobertura | Coverlet + ReportGenerator 5.5.1: 18.910/22.309 linhas (84,7%); 475/1.214 ramificações (39,1%); 600/1.140 métodos (52,6%) | Meta de 90% não atingida |
| Wiki | Sete páginas revisadas em `d548bc9`; complemento `39356e5` atualiza arquitetura, execução, testes, privacidade e evidências | Manual por quatro perfis e operação atual documentados |
| k6 | [Ensaio de consultas autenticadas](performance-2026-12-13.md): repetição com 2.369 requisições, 0% de erros, p95 20,38 ms | Executado localmente; não representa produção |
| Telemetria | OpenObserve recebeu logs, métricas HTTP e traces na VM; marcador da query ausente dos logs/traces; Portainer `primary` conectado, com seis containers | [Produção verificada em 1.0.24](evidencias/telemetria-vm-2026-12-14.json); portas 5080/9000 somente no loopback |
| Telas ADMIN | Login Google real, cursos, detalhes/edição de curso, usuários, formulário de coordenação e menu de conta | Conferidos em produção 1.0.19; sem alterar dados |
| Testes atuais | 151 testes backend (34 domínio, 84 aplicação, 33 integração), 21 frontend, lint/build e scanners aprovados nas PRs #560/#561 | Inclui limites de exceções, falhas de e-mail, privacidade, datas de certificado, FAQ e acesso negado |
| Publicação | Release 1.0.24, tag Git, quatro variantes de imagem e VM na revisão `7174112a`; HTTPS 200 e aplicação saudável | [Publicação corrigida e validada](evidencias/publicacao-1.0.24.json) |
| Interface publicada | Lista autenticada de usuários/cursos, menu da conta com nome acessível, acesso negado e retorno ao painel | Conferidos em produção 1.0.22 |
| Histórico | [Auditoria](auditoria-releases.md) cobre 1.0.7–1.0.24 e os campos de revisão das imagens | Duas lacunas históricas preservadas e duas divergências antigas explicitadas |
| Code Quality | [Análise completa da main](qualidade-2026-12-14.md) em `7174112a`, com C#, JavaScript/TypeScript e Python aprovados; API retornou zero achados abertos | Atende ao critério documentado de Excellent, acima de Good |

Os números de cobertura incluem migrations e snapshot gerados do EF Core.
Não houve exclusão de arquivos para elevar a porcentagem. O relatório do
backend não mede a interface. Os 21 testes atuais do frontend também não
comprovam cobertura de todas as telas.

## Critérios ainda abertos

- Aumentar a cobertura com cenários de negócio e ativar um gate obrigatório de 90%.
  O [relatório e o badge da baseline](cobertura-backend.md) identificam revisão,
  escopo e resultados abaixo da meta.
- Ampliar a execução k6 para fluxos autenticados de aluno
  e coordenação com anexos e volumes de dados representativos.
- Concluir a validação real de aluno em produção, incluindo envio, download e
  notificações. A [issue #480](https://github.com/jardimdesoftware/horamais/issues/480)
  não deve ser fechada apenas por testes sintéticos locais.
- Proteger `main` e corrigir o homepage do repositório para `https://horamais.me`.
  A conta disponível tem permissão WRITE; essas configurações exigem ADMIN.
- Tratar cinco alertas Dependabot ainda abertos no lockfile do frontend em
  14/12: quatro moderados e um baixo, em versões transitivas de glob/minimatch.
  Quatro são de desenvolvimento. Os scanners de imagem bloquearam os níveis
  alto/crítico; a aprovação desses gates não significa ausência de alertas menores.

Cada item só pode ser marcado como concluído com link para código, teste,
pipeline e evidência de execução aplicável. Pendências não foram fechadas em lote.
