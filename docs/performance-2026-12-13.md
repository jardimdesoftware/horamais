# Ensaio k6 — 13/12/2026

Ensaio local do backend baseado na revisão `60fcf5b`, com as alterações de
telemetria da issue #556. API .NET 8 em Release, PostgreSQL 15, S3Mock e Mailpit
descartáveis; OpenObserve e Portainer executados na mesma instalação Docker.
Docker Desktop: 12 CPUs visíveis e aproximadamente 3,69 GiB de RAM disponíveis
à VM Linux. A medição inclui contenção com os outros containers locais.

O k6 2.4.0 autenticou uma conta ADMIN sintética e consultou `/health`,
`/api/Campus`, `/api/Curso` e `/api/Atividade`. Rampa de dez segundos até cinco
usuários, 30 segundos estáveis e dez segundos de descida, com pausa de 300 ms
por iteração. Banco pequeno, preparado pelo seed, sem certificados de pessoas.

| Medida | Resultado |
|---|---|
| Requisições | 2.241, incluindo o login inicial |
| Iterações | 560 |
| Taxa média | 44,49 requisições/s |
| Checks | 2.240 aprovados; zero reprovados |
| Falhas HTTP | 0% |
| Duração média HTTP | 16,55 ms |
| p95 HTTP | 33,06 ms |
| p99 HTTP | 53,88 ms |
| Máximo HTTP | 114,17 ms |

Os três limites passaram: checks iguais a 100%, erros abaixo de 1% e p95
abaixo de 500 ms. O p95 de uma iteração inteira foi 423,5 ms, incluindo a pausa;
ele não é a latência de uma requisição.

O primeiro ensaio falhou no login porque o arquivo de variáveis preparado no
PowerShell foi escrito como uma única linha. Após corrigir o arquivo, o login
retornou 200 e o ensaio completo acima passou. Isso foi uma falha na preparação
local, sem alteração da autenticação da aplicação.

## Interpretação

Esse resultado demonstra consultas simples sob carga pequena no ambiente
descrito. Não estima a capacidade máxima nem mede produção, upload/download,
aprovação ou notificações. Antes de dimensionar a VM, ampliar os cenários e
popular volumes representativos; comparar p95, erros, CPU, memória e banco.

O ensaio também revelou que encaminhar todos os logs do Serilog ao provider
OTLP ignorava a filtragem pretendida. O logger de exportação foi isolado para
receber somente os metadados técnicos das requisições. A verificação de
privacidade deve ser repetida junto dos três sinais após cada alteração.

A verificação posterior com `scripts/operations/verify.py` confirmou ingestão
recente de logs e traces, métricas HTTP e ausência de um marcador aleatório
da query em ambos os sinais textuais. O Portainer confirmou `primary` conectado.

Execução reproduzível e limites: [observabilidade](observabilidade.md).
O JSON do k6 fica em `artifacts/performance/summary.json` na máquina de execução.

## Repetição após isolar o logger

O mesmo cenário passou novamente com o logger isolado da PR #559: 2.369
requisições, 592 iterações, 46,50 requisições/s, 100% dos checks válidos e zero
falhas HTTP. A média foi 11,85 ms, p95 20,38 ms e p99 33,94 ms.
O JSON está em `artifacts/performance/summary-private-logger.json` na máquina
de execução. A privacidade dos logs/traces foi verificada novamente após a carga.

As execuções não controlam cache e contenção de outros processos; a diferença
de latência não demonstra uma relação causal com a mudança do logger.
