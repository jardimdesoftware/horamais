# Changelog

Histórico das mudanças relevantes do HoraMais. As datas usam o fuso
America/Sao_Paulo. As tags são preservadas como publicadas no GitHub; frontend
e backend têm workflows próprios, portanto uma release não garante que ambos
os componentes tenham recebido uma nova imagem. Cada item identifica seu escopo.

Este histórico inicial resume as cinco releases mais recentes na data de sua
criação. Consulte as [releases anteriores](https://github.com/jardimdesoftware/horamais/releases)
para o histórico completo. O procedimento de atualização está em
[CONTRIBUTING.md](CONTRIBUTING.md#atualização-do-changelog).

## Não lançado

### Adições

- **Backend e infraestrutura:** exportação opcional de métricas, logs técnicos
  e traces HTTP para OpenObserve, Portainer restrito ao loopback e ensaio k6
  em ambiente descartável, com procedimentos de operação e limites documentados
  ([#556](https://github.com/jardimdesoftware/horamais/issues/556)).

### Correções

- **Backend:** diferencia token Google inválido de falha no provedor e falha
  de transporte SMTP de erros de configuração/programação. Cancelamento,
  falta de memória e respostas já iniciadas são propagados aos limites corretos;
  falhas individuais de envio ganham diagnóstico estruturado
  ([#556](https://github.com/jardimdesoftware/horamais/issues/556)).

- **CI/CD:** publica a revisão de merge uma vez por push na main, preserva o
  tipo da PR e vincula a release ao commit efetivamente construído. Evita
  cancelamentos provocados pela duplicação dos eventos de merge.
- **Frontend:** preserva o dia dos certificados nas telas de aluno e coordenação,
  completa o FAQ, identifica o menu da conta para leitores de tela e adiciona
  a página de acesso não permitido
  ([#556](https://github.com/jardimdesoftware/horamais/issues/556)).

- **Frontend:** restaura a abertura dos detalhes do curso e dos demais botões
  que funcionam como links, preservando o texto e os ícones sem interromper
  a renderização da página
  ([#548](https://github.com/jardimdesoftware/horamais/pull/548)).
- **Backend e frontend:** dependências atualizadas em conjunto, com AutoMapper
  e Entity Framework alinhados entre projetos e versões compatíveis com .NET 8,
  TypeScript 6 e os plugins de lint existentes. Os PRs de dependências sobrepostos
  foram consolidados para evitar conflitos de versão
  ([#546](https://github.com/jardimdesoftware/horamais/pull/546)).
- **CI/CD:** o build do frontend usa uma URL local de validação, permitindo
  validar PRs do Dependabot sem secrets de produção. Os workflows executam os
  testes do frontend e do backend antes de construir as imagens.

### Segurança

- **Infraestrutura:** retira o estado privado do Certbot do Git e bloqueia
  chaves PEM/JWK no CI. A conta ACME antiga exposta foi desativada; a conta e
  o certificado atuais da produção foram preservados
  ([#556](https://github.com/jardimdesoftware/horamais/issues/556)).

- **Backend:** biblioteca de configuração alinhada à versão 10.0.15 para
  remover do grafo da API dependências antigas de HTTP e expressões regulares
  trazidas pelo .NET Standard 1.6.1
  ([#548](https://github.com/jardimdesoftware/horamais/pull/548)).
- **Backend:** pacotes do Alpine atualizados na imagem de produção para
  corrigir a vulnerabilidade alta do OpenSSL detectada pelo Trivy
  ([#546](https://github.com/jardimdesoftware/horamais/pull/546)).
- **Frontend:** `cross-spawn` atualizado para 7.1.2 nas ferramentas de
  desenvolvimento, corrigindo o alerta crítico da dependência
  ([#546](https://github.com/jardimdesoftware/horamais/pull/546)).
- **Backend:** `System.Security.Cryptography.Xml` atualizado para 10.0.13,
  corrigindo os achados altos do Trivy durante a validação da administração
  de usuários ([#504](https://github.com/jardimdesoftware/horamais/issues/504)).
- **CI/CD:** gates de SAST e DAST antes da publicação e bloqueio de
  vulnerabilidades HIGH/CRITICAL pelo Trivy em AMD64 e ARM64, incluindo achados
  sem correção disponível ([#481](https://github.com/jardimdesoftware/horamais/issues/481)).
- **Backend:** rota legada de cadastro de aluno por senha removida, eliminando
  o aviso de antiforgery sem exceção no SAST
  ([#491](https://github.com/jardimdesoftware/horamais/issues/491)).
- **Frontend:** dependências `sharp` e `source-map-js` atualizadas e npm removido
  da imagem de produção para tratar os seis achados altos do Trivy
  ([#490](https://github.com/jardimdesoftware/horamais/issues/490)).
- **Backend:** runtime migrado da imagem Debian para a variante oficial Alpine
  com ICU e dados de fuso horário para eliminar os achados altos/críticos da
  imagem-base ([#489](https://github.com/jardimdesoftware/horamais/issues/489)).
- **Backend e frontend:** processos das imagens finais executados sem root,
  com migração das permissões do volume de chaves do backend
  ([#488](https://github.com/jardimdesoftware/horamais/issues/488)).

### Adições

- **Backend e frontend:** administração de contas e atribuição direta de
  coordenadores, inclusive antes do primeiro acesso com Google
  ([#504](https://github.com/jardimdesoftware/horamais/issues/504)).
- **Deploy:** orquestração automática da stack na VM após aprovação de ambos
  os workflows de produção, com imagens fixadas por digest, verificação de
  saúde e rollback em falha; a VM consulta a `main` por um timer
  ([#483](https://github.com/jardimdesoftware/horamais/issues/483)).
- **Armazenamento:** Garage substitui MinIO nos ambientes de produção e
  desenvolvimento, com bucket persistente e credencial própria da aplicação.
  Os objetos antigos do MinIO são descartados no corte
  ([#479](https://github.com/jardimdesoftware/horamais/issues/479)).

- **Documentação:** histórico de mudanças e orientações para atualizá-lo a cada
  contribuição e release ([#482](https://github.com/jardimdesoftware/horamais/issues/482)).

### Alterações

- **Backend e frontend:** entrada somente com Google institucional; formulários
  e endpoints legados de senha e convite deixam de atender no ambiente normal
  ([#504](https://github.com/jardimdesoftware/horamais/issues/504)).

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
