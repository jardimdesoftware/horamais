![License](https://img.shields.io/github/license/jardimdesoftware/horamais)
![Last Commit](https://img.shields.io/github/last-commit/jardimdesoftware/horamais)
![Top Languages](https://img.shields.io/github/languages/top/jardimdesoftware/horamais)
![Repo Size](https://img.shields.io/github/repo-size/jardimdesoftware/horamais)
![Contributors](https://img.shields.io/github/contributors/jardimdesoftware/horamais)
![Open Issues](https://img.shields.io/github/issues/jardimdesoftware/horamais)
[![Open PRs](https://img.shields.io/github/issues-pr/jardimdesoftware/horamais)](https://github.com/jardimdesoftware/horamais/pulls)
![Forks](https://img.shields.io/github/forks/jardimdesoftware/horamais)
![Stars](https://img.shields.io/github/stars/jardimdesoftware/horamais)
[Alertas de dependências no GitHub](https://github.com/jardimdesoftware/horamais/security/dependabot)
[![CI/CD Back-End](https://img.shields.io/github/actions/workflow/status/jardimdesoftware/horamais/production-back.yml?branch=main&label=CI%2FCD%20Back-End)](https://github.com/jardimdesoftware/horamais/actions/workflows/production-back.yml)
[![CI/CD Front-End](https://img.shields.io/github/actions/workflow/status/jardimdesoftware/horamais/production-front.yml?branch=main&label=CI%2FCD%20Front-End)](https://github.com/jardimdesoftware/horamais/actions/workflows/production-front.yml)


[![Cobertura backend — baseline d1ff311](./badges/cobertura-backend.svg)](docs/cobertura-backend.md)

[Code Quality — evidência de 14/12/2026](docs/qualidade-2026-12-14.md)

# 📘 HoraMais

[Aplicação](https://horamais.me) · [Wiki](https://github.com/jardimdesoftware/horamais/wiki)

---

Sistema de controle e registro de **horas complementares** para estudantes do curso de Engenharia de Software do IFPE - Campus Belo Jardim.

Esta aplicação permite que os estudantes cadastrem suas atividades extracurriculares, façam upload de certificados e acompanhem a contabilização de suas horas por meio de uma interface responsiva (mobile e desktop).

---

## 🚀 Funcionalidades

- 📥 Envio de certificados e comprovantes  
- 👨‍🎓 Cadastro e login de estudantes  
- 🧮 Cálculo automático das horas acumuladas  
- 🗂️ Validação de documentos  
- 📊 Painel com progresso individual  
- 📱 Interface responsiva (mobile e desktop)  

---

## 🛠️ Tecnologias Utilizadas

### Frontend  
![Next.js](https://img.shields.io/badge/Next.js-000?style=for-the-badge&logo=next.js&logoColor=white)
![TypeScript](https://img.shields.io/badge/TypeScript-3178C6?style=for-the-badge&logo=typescript&logoColor=white)

### Backend  
![.NET 8](https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)

### Banco de Dados  
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-316192?style=for-the-badge&logo=postgresql&logoColor=white)

### Outros  
![Git](https://img.shields.io/badge/Git-F05032?style=for-the-badge&logo=git&logoColor=white)
![GitHub](https://img.shields.io/badge/GitHub-181717?style=for-the-badge&logo=github&logoColor=white)
![GitHub Actions](https://img.shields.io/badge/GitHub_Actions-2088FF?style=for-the-badge&logo=github-actions&logoColor=white)
![Figma](https://img.shields.io/badge/Figma-F24E1E?style=for-the-badge&logo=figma&logoColor=white)
![Canva](https://img.shields.io/badge/Canva-00C4CC?style=for-the-badge&logo=canva&logoColor=white)

---

## 👥 Equipe do Projeto

| Nome              | Função             | GitHub |
|-------------------|--------------------|--------|
| Ingrid Santos     | Infra / DevSecOps  | [@ingriidssantoss](https://github.com/ingriidssantoss) |
| Erimilson Silva   | Dev Front-End      | [@Erysilva98](https://github.com/Erysilva98) |
| Erison Cavalcante | Dev Back-End       | [@erison7596](https://github.com/erison7596) |
| Victoria Tiburcio | UX Designer        | [@Mavi-Tiburcio](https://github.com/mavitiburcio) |

---

## 📚 Documentação

Consulte o [CHANGELOG](CHANGELOG.md) para o histórico de mudanças e o
[guia de contribuição](CONTRIBUTING.md) para atualizar o histórico a cada release.
Para atualizar instalações existentes para os contêineres sem root, siga a
[migração dos volumes e permissões](docs/containers-sem-root.md).
O [guia de deploy automático](docs/deploy-automatico.md) descreve a configuração
da VM, o timer de atualização e o procedimento de rollback.

### Provisionamento e remediação de contas

Defina `INITIAL_ADMIN_EMAIL` com o e-mail institucional do administrador
inicial. O acesso ao sistema é feito somente pela conta Google institucional.
O administrador atribui coordenadores diretamente em **Pessoas e acesso**,
inclusive criando uma conta sem senha para quem ainda não entrou. Alunos fazem
o primeiro acesso com Google e completam o cadastro da turma e matrícula.

Ao atualizar uma instalação antiga, o boot remove automaticamente a senha
conhecida das seis contas de demonstração que ainda a utilizem. Os dados
dessas contas permanecem; atribua coordenadores reais em **Pessoas e acesso**
e remova os usuários de demonstração que não forem necessários. Os endpoints
de senha e convite antigos ficam desativados fora dos testes. Ao entrar com
Google, uma conta antiga perde a senha local. A atualização invalida JWTs
anteriores, exigindo novo login.

Em produção, Nginx expõe HTTPS. Frontend e backend escutam no loopback da VM;
PostgreSQL e Garage ficam na rede interna. No Compose de desenvolvimento, as portas são
vinculadas a `127.0.0.1` para permitir acesso local sem exposição na rede.
Consulte a [configuração do Garage](docs/garage.md) antes do primeiro boot.
A troca do serviço começa com um bucket vazio; os objetos do MinIO antigo
serão descartados.

### Imagens Docker AMD64 e ARM64

SAST e DAST devem passar antes da publicação das imagens. O Trivy bloqueia
vulnerabilidades altas e críticas em cada arquitetura, inclusive sem correção
disponível. Consulte a [política de segurança do CI/CD](docs/seguranca-ci.md)
para cobertura, relatórios e reprodução dos scans.

Os workflows de frontend e backend geram imagens para `linux/amd64` e
`linux/arm64` em runners nativos. Cada imagem é verificada pelo Trivy antes de
ser enviada ao GitHub Container Registry (GHCR). Após as duas arquiteturas
passarem, o pipeline publica um manifest com a tag da versão e atualiza `latest`.
O Docker seleciona automaticamente a arquitetura da máquina ao baixar a imagem.

- Frontend: `ghcr.io/jardimdesoftware/horas-discentes-frontend:<versão>`
- Backend: `ghcr.io/jardimdesoftware/horas-discentes-backend:<versão>`

Para conferir as plataformas de uma versão publicada:

```sh
docker buildx imagetools inspect ghcr.io/jardimdesoftware/horas-discentes-frontend:latest
docker buildx imagetools inspect ghcr.io/jardimdesoftware/horas-discentes-backend:latest
```

As tags `build-<run_id>-<tentativa>-amd64` e `build-<run_id>-<tentativa>-arm64`
identificam as imagens intermediárias verificadas de cada execução. Use as tags
de versão ou `latest` no deploy. ARM de 32 bits não está incluído.

PRs executam os builds e scans das duas arquiteturas sem publicar imagens ou
releases. A publicação acontece nos eventos de produção já configurados
(`push` na `main` ou execução manual). O evento de PR integrada foi removido
para evitar publicação duplicada; releases são vinculadas ao SHA construído.
Mudanças apenas em Markdown na raiz, `docs/` e `badges/` não geram imagens.
A verificação de material privado continua executando em todos os PRs e pushes
na `main`, inclusive quando a mudança é somente documental.

A documentação do projeto está disponível na nossa [📖 Wiki](https://github.com/jardimdesoftware/horamais/wiki), contendo:

- 📌 Visão Geral do Projeto  
- 🧠 Relatórios de Sprint  
- 🔐 Contexto de Segurança  
- 🛠️ Estrutura de Infra  
- 🧱 Requisitos e Arquitetura  
- 🎨 UX / Protótipos  

---

## 📄 Licença

Este é um projeto acadêmico, desenvolvido sem fins lucrativos para a disciplina de Engenharia de Software no IFPE - Campus Belo Jardim.
