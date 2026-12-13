# Correções da Unidade 2 — 13/12/2026

O relatório do professor foi publicado em 10/12/2026 no canal do projeto.
O acompanhamento permanece na [issue #556](https://github.com/jardimdesoftware/horamais/issues/556).
A apresentação está prevista para 17/12/2026. A impressão unificada dos
pitch-decks é uma sugestão da disciplina, que depende da organização dos grupos.

## Evidências confirmadas

| Item | Evidência | Situação |
|---|---|---|
| Dependências | PRs [#554](https://github.com/jardimdesoftware/horamais/pull/554), [#555](https://github.com/jardimdesoftware/horamais/pull/555) e [#557](https://github.com/jardimdesoftware/horamais/pull/557); testes e scanners aprovados | Incorporadas |
| PR sobreposta | [#553](https://github.com/jardimdesoftware/horamais/pull/553) substituída pela atualização consolidada | Fechada |
| Branches | 21 branches locais e cinco remotas incorporadas removidas; branches de PRs resolvidas removidas separadamente | Limpeza conservadora; trabalho exclusivo preservado |
| ACME | [#558](https://github.com/jardimdesoftware/horamais/pull/558), [procedimento](seguranca-acme.md); conta exposta desativada, conta atual diferente e HTTPS 200 | Credencial invalidada; histórico compartilhado preservado |
| Backend | 133 testes da revisão `d1ff311` passaram contra PostgreSQL real | Executado localmente em Docker |
| Cobertura | Coverlet + ReportGenerator 5.5.1: 18.910/22.309 linhas (84,7%); 475/1.214 ramificações (39,1%); 600/1.140 métodos (52,6%) | Meta de 90% não atingida |
| Wiki | Sete páginas revisadas, commit `d548bc9` na wiki: arquitetura, manual, execução, testes, privacidade, início e evidências | Publicado |
| k6 | [Ensaio de consultas autenticadas](performance-2026-12-13.md): 2.241 requisições, 0% de erros, p95 33,06 ms | Executado localmente; não representa produção |
| Telemetria | OpenObserve recebeu logs, métricas HTTP e traces da API local; marcador da query ausente dos logs/traces; Portainer `primary` conectado | Validado localmente; instalação na VM pendente |
| Telas ADMIN | Login Google real, cursos, detalhes/edição de curso, usuários, formulário de coordenação e menu de conta | Conferidos em produção 1.0.19; sem alterar dados |
| Correções locais | 139 testes backend (34 domínio, 80 aplicação, 25 integração), 21 frontend, lint e build frontend aprovados | Inclui datas de certificado, FAQ, acesso negado e privacidade da telemetria |

Os números de cobertura incluem migrations e snapshot gerados do EF Core.
Não houve exclusão de arquivos para elevar a porcentagem. O relatório do
backend não mede a interface. Os dez testes atuais do frontend também não
comprovam cobertura de todas as telas.

## Critérios ainda abertos

- Aumentar a cobertura com cenários de negócio e publicar relatório e gate de 90%.
- Comprovar os três sinais de telemetria e o gerenciador de containers na VM.
- Ampliar a execução k6 para fluxos autenticados de aluno
  e coordenação com anexos e volumes de dados representativos.
- Concluir a validação real de aluno em produção, incluindo envio, download e
  notificações. A [issue #480](https://github.com/jardimdesoftware/horamais/issues/480)
  não deve ser fechada apenas por testes sintéticos locais.
- Proteger `main` e corrigir o homepage do repositório para `https://horamais.me`.
  A conta disponível tem permissão WRITE; essas configurações exigem ADMIN.
- Reconciliar cada entrada do CHANGELOG com as releases e imagens efetivamente
  publicadas. Preservar tags históricas e registrar imagens antigas indisponíveis.
- Verificar o critério de Code Quality com a ferramenta exigida. Zero alertas
  de CodeQL não equivale a uma classificação de qualidade "acima de Good".

Cada item só pode ser marcado como concluído com link para código, teste,
pipeline e evidência de execução aplicável. Pendências não foram fechadas em lote.
