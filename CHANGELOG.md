# Changelog

Histórico das mudanças relevantes do HoraMais. As datas usam o fuso
America/Sao_Paulo. As tags são preservadas como publicadas no GitHub; frontend
e backend têm workflows próprios, portanto uma release não garante que ambos
os componentes tenham recebido uma nova imagem. Cada item identifica seu escopo.

O histórico foi reconciliado em 13–14/12/2026 com as notas de release e os
metadados das imagens AMD64/ARM64. A [auditoria de releases](docs/auditoria-releases.md)
registra duas imagens ausentes e divergências entre tags Git e imagens em
1.0.20/1.0.21. Consulte as [releases anteriores](https://github.com/jardimdesoftware/horamais/releases)
e o [guia de contribuição](CONTRIBUTING.md#atualização-do-changelog).

## Não lançado

### Correções

- **Backend:** datas de certificados recebidas sem fuso passam a ser gravadas
  em UTC preservando o dia informado, corrigindo falhas de envio/edição no PostgreSQL.
- **Frontend e backend:** notificações exigem coordenador autenticado e vínculo
  com o curso/turma. O navegador usa Long Polling pelo BFF, mantendo o JWT no servidor.
- **Frontend:** atualiza as versões transitivas vulneráveis de glob/minimatch,
  preservando o contrato CommonJS antigo dos consumidores de minimatch 3.

### Alterações

- **CI/CD:** cobertura de linhas do backend passa a ter gate obrigatório de 90%,
  com relatório combinado das quatro camadas e artefatos por arquitetura.
  Uma checagem independente executa em todos os PRs para permitir proteção da main.
- **Documentação:** remove o antigo gerador de badge que gravava diretamente na
  main; o README aponta para os alertas atuais no GitHub.
- **Testes e operação:** amplia testes de fluxos de cadastro Google, turmas, alunos,
  certificados, e-mails e notificações em PostgreSQL descartável; disponibiliza
  política e script verificável de proteção do repositório
  ([#556](https://github.com/jardimdesoftware/horamais/issues/556)).

## [1.0.24](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.24) — 2026-12-14

### Correções

- **CI/CD:** documentação e badges deixam de gerar imagens/releases; o poller
  preserva a revisão efetivamente implantada nesses casos. A checagem de
  material privado continua em todos os PRs e pushes na main, inclusive documentais.
- **Segurança:** ambientes locais e artefatos de validação ficam fora do índice;
  o CI também recusa arquivos `.env` adicionados à força, preservando modelos
  `.env.example`. O teste de tratamento de exceções descarta o leitor de resposta.
- **Documentação:** reconcilia releases e imagens históricas, publica baseline
  de cobertura e corrige links do README e convenções de autoria
  ([#561](https://github.com/jardimdesoftware/horamais/pull/561)).
- **Publicação:** tag, quatro variantes de imagem e VM conferidas em
  `7174112a`; HTTPS 200, aplicação saudável e telemetria confirmada.

## [1.0.23](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.23) — 2026-12-14

### Correções

- **Backend:** falhas de autenticação, SMTP, middleware e worker deixam de
  ocultar cancelamento, erros de configuração e falhas fatais
  ([#560](https://github.com/jardimdesoftware/horamais/pull/560)). A suíte passa
  a 151 testes backend, com novos cenários de exceções e lembretes.
- **Publicação:** tag, imagens AMD64/ARM64 e VM conferidas em `74e46433`;
  HTTPS 200, aplicação saudável e ingestão dos três sinais confirmada.

## [1.0.22](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.22) — 2026-12-13

### Adições

- **Backend e infraestrutura:** métricas, logs técnicos e traces no OpenObserve,
  Portainer privado e ensaio k6 descartável
  ([#559](https://github.com/jardimdesoftware/horamais/pull/559)). A ingestão dos
  três sinais e o acesso administrativo restrito foram verificados na VM.

### Correções

- **CI/CD:** remove publicação duplicada por PR fechada, preserva o tipo da PR,
  vincula a release ao commit construído e tolera falha somente na gravação de cache.
- **Frontend:** preserva o dia dos certificados, completa o FAQ, identifica o
  menu da conta e adiciona a página de acesso não permitido (#559).
- **Publicação:** tag Git, imagens backend/frontend nas duas arquiteturas e VM
  conferidas na revisão `eb96a6c2`; HTTPS 200 e serviços saudáveis.

## [1.0.21](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.21) — 2026-12-13

### Alterações

- **Frontend:** as imagens publicadas contêm a atualização consolidada da
  PR [#555](https://github.com/jardimdesoftware/horamais/pull/555), na revisão `d1ff311`.
  A tag Git aponta para `60fcf5b`; as notas automáticas incluem #557/#558,
  que ainda não estavam nessas imagens. Veja a auditoria.

### Segurança

- **Repositório e VM:** estado privado do Certbot retirado do Git e scanner
  de chaves no CI ([#558](https://github.com/jardimdesoftware/horamais/pull/558)).
  A conta ACME exposta foi desativada em 13/12; a conta atual e HTTPS foram preservados.
  Essa correção do repositório não prova que as imagens 1.0.21 contenham o commit da tag.

## [1.0.20](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.20) — 2026-12-13

### Alterações

- **Backend:** atualização de dez dependências, com validação em .NET 8
  ([#554](https://github.com/jardimdesoftware/horamais/pull/554)). Ambas as imagens
  apontam para `510beed`, anterior à PR #555. A tag Git aponta para `d1ff311`;
  a atualização do frontend citada nas notas automáticas chegou às imagens 1.0.21.

## [1.0.19](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.19) — 2026-12-01

### Correções

- **Frontend:** restaura detalhes de curso e botões usados como links
  ([#548](https://github.com/jardimdesoftware/horamais/pull/548)); atualiza dependências
  ([#550](https://github.com/jardimdesoftware/horamais/pull/550)).

### Segurança

- **Backend:** biblioteca de configuração alinhada à versão 10.0.15 para retirar
  dependências antigas de HTTP e expressões regulares do grafo da API (#548).

## [1.0.18](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.18) — 2026-12-01

### Correções

- **Backend e frontend:** consolida dependências, alinhando AutoMapper/Entity
  Framework e compatibilidade com .NET 8, TypeScript 6 e ESLint
  ([#546](https://github.com/jardimdesoftware/horamais/pull/546)).
- **CI/CD:** testes executados antes das imagens; build de PR sem secrets de produção.

### Segurança

- **Backend:** atualiza pacotes Alpine para corrigir o achado alto de OpenSSL.
- **Frontend:** atualiza cross-spawn para corrigir o alerta crítico (#546).

## [1.0.17](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.17) — 2026-11-07

### Correções

- **Infraestrutura:** o proxy de produção alcança os hubs SignalR pela porta
  local do backend, restabelecendo as notificações em tempo real
  ([#480](https://github.com/jardimdesoftware/horamais/issues/480)).

## [1.0.16](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.16) — 2026-11-06

### Correções

- **Backend e frontend:** coordenadores com e-mail `@docente.ifpe.edu.br` ou
  `@belojardim.ifpe.edu.br` podem ser cadastrados no painel e entrar com Google
  ([#523](https://github.com/jardimdesoftware/horamais/issues/523)).

### Segurança

- **Frontend:** Next.js, Zod e `follow-redirects` atualizados para versões
  corrigidas após os alertas de segurança na validação do deploy
  ([#523](https://github.com/jardimdesoftware/horamais/issues/523)).
- **Backend:** interface interativa do Swagger restrita ao desenvolvimento.
  O esquema OpenAPI continua disponível em produção
  ([#523](https://github.com/jardimdesoftware/horamais/issues/523)).

## [1.0.15](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.15) — 2026-10-18

### Adições

- **Backend e frontend:** administração de contas e atribuição direta de
  coordenadores, inclusive antes do primeiro login Google
  ([#506](https://github.com/jardimdesoftware/horamais/pull/506), issue #504).

### Alterações

- **Backend e frontend:** entrada institucional por Google; fluxos legados de
  senha e convite restritos aos testes de compatibilidade.

### Segurança

- **Backend:** System.Security.Cryptography.Xml atualizado para 10.0.13,
  corrigindo os achados altos identificados durante a validação.

## [1.0.14](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.14) — 2026-10-18

### Adições

- **Infraestrutura:** deploy automático na VM por digest, com healthcheck e
  rollback após aprovação dos dois componentes
  ([#499](https://github.com/jardimdesoftware/horamais/pull/499), issue #483).
  A imagem frontend foi localizada; o manifest backend 1.0.14 está indisponível.

## [1.0.13](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.13) — 2026-10-11

### Alterações

- **Armazenamento:** Garage substitui MinIO, com bucket persistente e credencial
  própria; os objetos antigos são descartados no corte
  ([#498](https://github.com/jardimdesoftware/horamais/pull/498), issue #479).

## [1.0.12](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.12) — 2026-10-11

### Segurança

- **CI/CD:** gates SAST/DAST e bloqueio HIGH/CRITICAL do Trivy em AMD64 e ARM64,
  incluindo achados sem correção disponível
  ([#487](https://github.com/jardimdesoftware/horamais/pull/487), issue #481).

## [1.0.11](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.11) — 2026-10-11

### Segurança

- **Backend:** remove cadastro legado de aluno por senha, eliminando o aviso
  de antiforgery sem exceção no SAST
  ([#495](https://github.com/jardimdesoftware/horamais/pull/495), issue #491).

## [1.0.10](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.10) — 2026-10-11

### Segurança

- **Frontend:** atualiza sharp/source-map-js e remove npm da imagem final para
  tratar os achados altos do Trivy
  ([#494](https://github.com/jardimdesoftware/horamais/pull/494), issue #490).

## [1.0.9](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.9) — 2026-10-11

### Segurança

- **Backend:** migra runtime para Alpine com ICU e dados de fuso para tratar
  vulnerabilidades da imagem-base
  ([#493](https://github.com/jardimdesoftware/horamais/pull/493), issue #489).

## [1.0.8](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.8) — 2026-10-10

### Adições

- **Documentação:** CHANGELOG e guia de contribuição
  ([#484](https://github.com/jardimdesoftware/horamais/pull/484), issue #482).

### Segurança

- **Backend e frontend:** processos finais sem root, com migração das permissões
  do volume de chaves ([#492](https://github.com/jardimdesoftware/horamais/pull/492), issue #488).

## [1.0.7](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.7) — 2026-10-06

### Segurança

- **Aplicação e infraestrutura:** restrição de acesso a recursos e remoção de
  credenciais de seed ([#476](https://github.com/jardimdesoftware/horamais/pull/476)).

## [1.0.6](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.6) — 2026-10-06

### Adições

- **Frontend:** primeiro acesso com Google sem senha local
  ([#473](https://github.com/jardimdesoftware/horamais/pull/473)).
- **Backend:** cadastro com Google sem senha local
  ([#472](https://github.com/jardimdesoftware/horamais/pull/472)).

## [1.0.5](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.5) — 2026-09-30

### Alterações

- **Frontend:** atualização de listr2, react-is-19, @react-pdf/pdfkit e
  get-east-asian-width
  ([#467](https://github.com/jardimdesoftware/horamais/pull/467),
  [#466](https://github.com/jardimdesoftware/horamais/pull/466),
  [#465](https://github.com/jardimdesoftware/horamais/pull/465),
  [#464](https://github.com/jardimdesoftware/horamais/pull/464)).
- **Backend:** atualização do grupo de dependências da camada Application
  ([#461](https://github.com/jardimdesoftware/horamais/pull/461)).

## [1.0.4](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.4) — 2026-09-29

### Adições

- **Infraestrutura (frontend e backend):** publicação de imagens Docker para
  AMD64 e ARM64 ([#460](https://github.com/jardimdesoftware/horamais/pull/460)).

## [1.0.3](https://github.com/jardimdesoftware/horamais/releases/tag/1.0.3) — 2026-09-29

### Segurança

- **Frontend e backend:** correção de vulnerabilidades nas dependências npm e
  NuGet ([#459](https://github.com/jardimdesoftware/horamais/pull/459)).
