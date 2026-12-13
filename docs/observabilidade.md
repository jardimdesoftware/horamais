# Observabilidade e operação

O backend exporta métricas HTTP, traces e logs operacionais por OTLP/HTTP
quando `OTEL_EXPORTER_OTLP_ENDPOINT` está definido. Sem essa variável, a API
continua funcionando sem exportador. O destino usa os caminhos `/v1/metrics`,
`/v1/traces` e `/v1/logs` relativos à base configurada.

## Instalação na VM

Execute na pasta do repositório, com Python 3 e Docker Compose disponíveis:

```sh
bash scripts/operations/install.sh .
```

O script cria OpenObserve e Portainer, volumes persistentes, limites de memória
e rotação de logs. As imagens estão fixadas por digest. As senhas aleatórias
ficam somente em `.operations/`, ignorada pelo Git, com permissão 600. O
Portainer tem acesso administrativo ao Docker; compartilhe seu acesso somente
com operadores autorizados. Não publique suas portas na Internet.

Os serviços escutam no loopback da VM. Acesse com um túnel SSH:

```sh
ssh -L 5080:127.0.0.1:5080 -L 9000:127.0.0.1:9000 ubuntu@horamais.me
```

Abra `http://localhost:5080` e `http://localhost:9000`. As credenciais estão em
`.operations/runtime.env` e `.operations/portainer-password`; nunca as inclua
em capturas ou relatórios públicos. O usuário do Portainer é `admin`.

Para ativar a exportação, incorpore as duas variáveis de
`.operations/telemetry.env` no `.env` da aplicação. Recrie somente o backend
usando os digests aprovados em `.deploy/current.env`, conforme o
[procedimento de deploy](deploy-automatico.md). Não troque uma imagem aprovada
por `latest` para habilitar a telemetria.

## Dados e consultas

- Traces: somente método, template da rota, status HTTP e metadados de protocolo.
  A URL completa, query string, identidade e cabeçalhos são removidos.
- Logs exportados: apenas a categoria `Back.API.Observability`, com método,
  template da rota, status e duração. Não exporta os logs gerais de aplicação.
- Métricas: instrumentação HTTP do ASP.NET Core/HttpClient e meter do runtime.
- Retenção do OpenObserve: sete dias. A remoção ocorre pelo compactador;
  verifique o uso de disco e mantenha a VM com espaço livre.

No OpenObserve, selecione a organização `default` e as abas Logs, Metrics e
Traces. Gere tráfego e aguarde os lotes de exportação. Verifique as três
categorias, o `service.name=horamais-backend`, status e duração das rotas.
Os nomes dos streams são definidos pelo receptor; não dependem de IDs de aluno.

Para conferir a ingestão e a privacidade por API, na raiz da instalação:

```sh
python3 scripts/operations/verify.py
# Na stack de carga local: acrescente --backend http://127.0.0.1:15010
```

O script faz uma consulta de saúde com marcador aleatório e confirma sua
ausência nos logs/traces recebidos, sem imprimir credenciais nem registros.

O Portainer deve mostrar o endpoint Docker `primary` conectado e os containers
da aplicação. Visualização não substitui os healthchecks nem o rollback do CI.

## Ensaio de carga

```sh
APP_DOCKER_NETWORK=horamais_rede-back-dev bash scripts/performance/run.sh
```

Antes, instale a stack operacional nessa rede e mantenha
`.operations/telemetry.env`. O ensaio cria PostgreSQL, S3Mock, Mailpit e API
descartáveis. O k6 autentica um ADMIN sintético e consulta saúde, campi, cursos
e atividades, com cinco usuários por 30 segundos após a rampa de subida.
Limites: menos de 1% de falhas, todos os checks válidos e p95 abaixo de 500 ms.
O alvo aceita apenas nomes/endereços locais. O script remove a stack e seus
volumes ao terminar; o relatório fica em `artifacts/performance/summary.json`.

Esse ensaio mede consultas e autenticação inicial com uma base pequena.
Não demonstra capacidade máxima, carga de certificados nem desempenho da VM
de produção. Registre hardware, revisão, volume de dados e resultados antes de
comparar execuções. Consulte as [evidências da U2](unidade2.md).
