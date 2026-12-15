# Cobertura do backend — 14/12/2026

A medição da revisão `ac23365c25bf1f16f4b88031403639ea30d37ba9` atingiu
**92,23% de linhas**, acima da meta obrigatória de 90%. Os **167 testes** passaram:
34 de domínio, 87 de aplicação e 46 de integração com PostgreSQL real descartável.
O [resumo exportado](evidencias/cobertura-ac23365.json) identifica revisão,
data, ferramentas, contagens e escopo.

| Medida | Contagem | Resultado |
|---|---|---|
| Linhas | 20.671 / 22.413 | 92,23% |
| Branches | 831 / 1.276 | 65,13% |
| Métodos | 1.031 / 1.155 | 89,26% |

Os percentuais acima são calculados pelas contagens. O ReportGenerator exibe
92,2%, 65,1% e 89,2% por truncamento; o gate compara os inteiros sem arredondar.
A meta obrigatória é de linhas; branches e métodos são publicados separadamente.

| Assembly | Linhas | Branches |
|---|---|---|
| Back.API | 83,4% | 64,6% |
| Back.Application | 90,5% | 64,2% |
| Back.Domain | 90,3% | sem branches instrumentadas |
| Back.Infrastructure | 92,9% | 67% |

## Escopo e evidências

As quatro camadas estão incluídas. Não foram adicionadas exclusões nem testes
que executam migrations ou snapshots somente para elevar a porcentagem. As 25
classes geradas continuam com 16.327/17.380 linhas cobertas. Nas outras classes,
a cobertura passou de 52,4% na baseline para **4.344/5.033 linhas — 86,31%**.
Essa separação explica a composição do total, sem alterar o resultado do gate.

Os novos cenários exercitam cadastro e tickets Google, autorização entre cursos,
rotatividade de códigos, matrícula e remoção em cascata, envio/edição/download de
certificados, correção de horas e aprovação idempotente, conclusão e aviso à
secretaria, lembretes, revogação de acesso e notificações SignalR autenticadas.
O teste com PostgreSQL reproduziu e corrigiu o erro de datas sem fuso no envio.

Somente as fronteiras externas de identidade Google, e-mail e armazenamento são
substituídas na fixture isolada. A aplicação continua verificando a assinatura e
a audiência com Google.Apis.Auth na implementação de produção. Os testes usam
tickets/JWTs emitidos pela aplicação, Identity, HTTP, autorização, EF e PostgreSQL
reais. Esses testes não substituem o aceite com uma conta ALUNO em produção (#480).

## Gate obrigatório

[Backend quality](../.github/workflows/backend-quality.yml) executa em todos os
PRs e pushes na main, inclusive documentais, com o check `Backend / coverage 90%`.
O pipeline de imagem também coleta e verifica cobertura em AMD64 e ARM64 antes
de publicar. HTML, Cobertura, JSON e badges ficam nos artefatos por 14 dias.

O [verificador](../scripts/quality/check-coverage.mjs) rejeita relatórios parciais,
contagens inválidas e resultados abaixo de 90%, sem confiar no percentual
arredondado. A política de proteção exige esse check; sua aplicação no GitHub
continua dependendo de ADMIN, conforme o [procedimento](protecao-repositorio.md).

O badge do README identifica a revisão medida; o check e seus artefatos mostram
as medições seguintes. Os 29 testes frontend não são apresentados como cobertura
de todas as páginas: algumas suítes carregam TypeScript por transpile/VM.

## Reproduzir

Com .NET 8, Docker e Node 22, usando uma pasta de resultados nova:

```sh
cd back/Back.API
dotnet test Back.sln -c Release --collect:'XPlat Code Coverage' --results-directory ../TestResults/coverage
cd ../..
dotnet tool install dotnet-reportgenerator-globaltool --version 5.5.1 --tool-path /tmp/horamais-reportgenerator
/tmp/horamais-reportgenerator/reportgenerator '-reports:back/TestResults/coverage/**/coverage.cobertura.xml' '-targetdir:back/TestResults/coverage/merged' '-reporttypes:Html;Cobertura;JsonSummary;Badges'
node scripts/quality/check-coverage.mjs back/TestResults/coverage/merged/Summary.json
```

## Baseline preservada

A medição de 13/12 na revisão `d1ff311` teve 133 testes, 18.910/22.309 linhas
(84,7%) e 475/1.214 branches (39,1%). O [resumo histórico](evidencias/cobertura-d1ff311.json)
continua disponível. A nova medição substitui o badge; o histórico não foi regravado.
