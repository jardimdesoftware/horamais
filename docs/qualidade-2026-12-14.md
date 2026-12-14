# Code Quality — 14/12/2026

A análise completa da `main` na revisão
`7174112af49979f25a6999e48c73b5e13d08eb7b` terminou com sucesso em C#,
JavaScript/TypeScript e Python. Após a execução, a API de Code Quality retornou
**zero achados abertos**.

Esse resultado atende ao critério **Excellent** da
[definição oficial do GitHub](https://docs.github.com/en/code-security/reference/code-quality/metrics-and-ratings),
acima de Good. A classificação foi derivada do critério documentado; não é uma
captura da nota na interface. A evidência não depende da contagem de alertas de
segurança nem da cobertura de testes, que são medidas diferentes.

- [Análise da main](https://github.com/jardimdesoftware/horamais/actions/runs/49210313231).
- [Resumo sanitizado](evidencias/qualidade-2026-12-14.json), com revisão, data e idiomas.
- Correções: [#560](https://github.com/jardimdesoftware/horamais/pull/560) e
  [#561](https://github.com/jardimdesoftware/horamais/pull/561).

Para repetir a leitura com uma conta autorizada:

```sh
gh api -H 'X-GitHub-Api-Version: 2026-03-10' \
  'repos/jardimdesoftware/horamais/code-quality/findings?state=open&per_page=100'
```

O resultado descreve a revisão e a análise identificadas. Novas mudanças ou
regras podem produzir novos achados. A cobertura de 90% continua pendente;
consulte a [baseline de cobertura](cobertura-backend.md).
