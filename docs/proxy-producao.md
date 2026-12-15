# Proxy de produção do HoraMais

O registro A de `horamais.me` aponta para o IPv4 público da VM. O Nginx do host
recebe HTTP e HTTPS. O frontend encaminha `/api/` pela rede do Compose. As
notificações do navegador usam `/api/realtime/turma` e `/api/realtime/certificado`
com Long Polling autenticado pelo BFF; o JWT permanece no servidor. O Nginx
preserva `/hubs/` para clientes diretos autenticados do backend.

## Portas e configuração

O frontend usa `PORT_MACHINE_FRONTEND=127.0.0.1:3000`. O backend usa
`PORT_MACHINE_BACKEND=5000` com bind exclusivo em `127.0.0.1`. PostgreSQL e
Garage ficam na rede privada do Compose. No firewall da VM e na rede Oracle,
mantenha o ingresso web nas portas 80 e 443 e restrinja SSH às origens autorizadas.

Ao atualizar uma instalação antiga, troque `PORT_MACHINE_BACKEND=127.0.0.1:5000`
por `PORT_MACHINE_BACKEND=5000` no `.env` antes de rodar o deploy. O Compose
aplica o endereço de loopback ao publicar a porta.

Configure as URLs públicas no `.env` da VM e registre
`https://horamais.me/api/auth/callback/google` no cliente OAuth do Google.

```dotenv
NEXTAUTH_URL=https://horamais.me
NEXT_PUBLIC_API_URL=
CORS_ALLOWED_ORIGIN=https://horamais.me
```

Em uma instalação nova, coloque o `map` no contexto `http`, por exemplo em
`/etc/nginx/conf.d/horamais-websocket.conf`. Aplique as duas rotas no bloco do
site `horamais.me` em `/etc/nginx/sites-available/`. Ajuste as portas do exemplo
se os valores do `.env` forem diferentes.

```nginx
map $http_upgrade $horamais_connection_upgrade {
    default upgrade;
    ''      close;
}
```

```nginx
client_max_body_size 20m;

location /hubs/ {
    proxy_pass http://127.0.0.1:5000;
    proxy_http_version 1.1;
    proxy_set_header Host $host;
    proxy_set_header X-Forwarded-Proto $scheme;
    proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
    proxy_set_header Upgrade $http_upgrade;
    proxy_set_header Connection $horamais_connection_upgrade;
    proxy_read_timeout 120s;
}

location / {
    proxy_pass http://127.0.0.1:3000;
    proxy_set_header Host $host;
    proxy_set_header X-Forwarded-Proto $scheme;
    proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
}
```

Os cabeçalhos `Upgrade` e `Connection` precisam ser encaminhados explicitamente
para o WebSocket. [Documentação do Nginx](https://nginx.org/en/docs/http/websocket.html)

## Certificado, verificação e recuperação

Para a primeira emissão, habilite o site HTTP com `server_name horamais.me`,
valide com `sudo nginx -t` e recarregue o Nginx. Use
`sudo certbot --nginx --redirect -d horamais.me` para emitir o certificado e
configurar o redirecionamento. Confira o agendamento do Certbot e use
`sudo certbot renew --dry-run` para testar a renovação. Preserve a configuração
do site e `/etc/letsencrypt` no backup da VM.
[Documentação do Certbot](https://eff-certbot.readthedocs.io/en/stable/using.html#renewing-certificates)

Após uma alteração, confira o redirecionamento HTTP, a sessão e o login Google
com uma conta de teste autorizada. Envie e baixe um certificado de teste e
confirme a atualização em tempo real em uma segunda sessão. Para isolar o
caminho dos hubs, confira que uma negociação sem sessão é recusada com 401.
Uma resposta 200 anônima deixou de ser um resultado esperado.

```sh
curl -s -o /dev/null -w '%{http_code}\n' -X POST 'http://127.0.0.1:5000/hubs/turma/negotiate?negotiateVersion=1'
curl -s -o /dev/null -w '%{http_code}\n' -X POST 'https://horamais.me/api/realtime/turma/negotiate?negotiateVersion=1'
curl -s -o /dev/null -w '%{http_code}\n' -X POST 'https://horamais.me/api/realtime/certificado/negotiate?negotiateVersion=1'
```

Se o retorno local funcionar e o público falhar, confira o destino da rota e
os logs do Nginx. Para reverter uma alteração do proxy, restaure a cópia da
configuração anterior, execute `sudo nginx -t` e recarregue o serviço somente
após a validação. A atualização e o rollback dos containers seguem o
[procedimento de deploy na VM](deploy-automatico.md).
