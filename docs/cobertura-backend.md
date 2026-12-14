# Cobertura do backend — baseline de 13/12/2026

Revisão medida: `d1ff311764172df5bc80a176690c3785d2ae9047`. Os 133 testes passaram,
incluindo integração com PostgreSQL real. Coverlet 6.0.4 e ReportGenerator 5.5.1
combinaram os três relatórios; o [resumo exportado](evidencias/cobertura-d1ff311.json)
permite conferir contagens, data e escopo. O badge identifica essa revisão e
não é uma medição contínua da main.

| Medida | Contagem | Cobertura |
|---|---|---|
| Linhas | 18.910 / 22.309 | 84,7% |
| Ramificações | 475 / 1.214 | 39,1% |
| Métodos | 600 / 1.140 | 52,6% |

| Assembly | Linhas | Ramificações |
|---|---|---|
| Back.API | 46.8% | 27% |
| Back.Application | 55.6% | 36.3% |
| Back.Domain | 84% | sem ramificações instrumentadas |
| Back.Infrastructure | 90.3% | 49.7% |

## Interpretação e trabalho pendente

A meta de 90% **não foi atingida**. Não foram excluídos arquivos para aumentar a
porcentagem. Migrations e snapshot gerados do EF Core estão incluídos e afetam
o total; confira também os números por camada, especialmente API e aplicação.
Testes passando e boa cobertura de migrations não comprovam os fluxos de negócio.

Das 22.309 linhas instrumentadas, 17.380 pertencem a 25 classes de migrations
e snapshot, com 16.327 cobertas. Nas demais classes há 2.583 de 4.929 linhas
cobertas (52,4%). Esse recorte descritivo usa os nomes das classes no relatório;
não alterou a configuração do Coverlet nem a métrica total de 84,7%.

Após essa baseline, a PR #559 levou a suíte a 139 testes e adicionou casos de
privacidade da telemetria. Esse novo total de testes não foi apresentado como
uma nova porcentagem de cobertura. Os 21 testes do frontend também não medem
a cobertura de todas as páginas; o carregamento via transpile/VM de algumas
suítes exige cuidado antes de ativar instrumentação de cobertura no Jest.

A PR #560 amplia os testes dos limites de exceção e lembretes. Novos testes
não alteram este badge: é necessária uma nova execução de cobertura para
publicar porcentagens da revisão seguinte.

Prioridades: fluxos completos de turma/aluno/certificado; autorização entre
cursos; aprovação/reprovação e limites de horas; falhas em anexos/persistência;
revogação de acesso. Implementar um gate obrigatório de 90% sem atingir a meta
deixaria a publicação bloqueada. A ampliação da suíte e a ativação desse gate
permanecem explicitamente na issue #556.

## Reproduzir

Exemplo Linux, com .NET 8, Docker e Testcontainers configurados:

```sh
cd back/Back.API
dotnet test Back.sln --configuration Release --collect:'XPlat Code Coverage' --results-directory ../TestResults/unidade2
dotnet tool install dotnet-reportgenerator-globaltool --version 5.5.1 --tool-path /tmp/reportgenerator
/tmp/reportgenerator/reportgenerator '-reports:../TestResults/unidade2/**/coverage.cobertura.xml' '-targetdir:../TestResults/unidade2/merged' '-reporttypes:Html;Cobertura;JsonSummary;Badges'
```

Use uma pasta de resultados vazia por execução para não misturar revisões.
Registre a nova revisão e substitua resumo/badge somente após a medição real.
