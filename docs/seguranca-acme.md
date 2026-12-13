# Material ACME e certificados

O estado gerenciado pelo Certbot não pertence ao repositório. Contas, chaves,
certificados e configurações de renovação ficam em `/etc/letsencrypt` na VM,
com acesso administrativo. O diretório legado `nginx/certbot/certbot-data/`
está ignorado. O CI recusa chaves privadas PEM/JWK em arquivos versionados.

## Remediação de 13/12/2026

O relatório da Unidade 2 identificou uma chave de conta ACME no histórico do
Git. Os arquivos gerenciados foram retirados do índice, preservando os arquivos
locais; não houve exclusão de certificados da VM.

A impressão pública da chave exposta foi comparada com as contas de produção:
eram diferentes. A conta antiga ainda estava válida na autoridade ACME e foi
desativada. O retorno autenticado da autoridade confirmou `deactivated`.
A produção manteve sua conta e certificado atuais. HTTPS respondeu 200 após
a remediação; o certificado continua válido até 16/01/2027.

A remoção do estado atual do Git não elimina cópias em commits antigos ou
clones. A chave antiga deve continuar sendo tratada como comprometida e nunca
ser reutilizada. Reescrever o histórico compartilhado não é necessário para
invalidá-la e não foi realizado.

## Operação

- Não copiar `/etc/letsencrypt` para o Git, imagens, issues ou logs de CI.
- Fazer backup criptografado e restrito do estado do Certbot.
- Em incidente, identificar se a chave afetada é de conta ACME ou do certificado
  TLS. São credenciais distintas e exigem procedimentos diferentes.
- Após manutenção, verificar `sudo certbot certificates`, o timer de renovação
  e a resposta HTTPS pública. Não publicar o conteúdo de arquivos de chaves.

As configurações Nginx atuais estão em [proxy-producao.md](proxy-producao.md).
