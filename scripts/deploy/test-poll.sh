#!/usr/bin/env bash
set -Eeuo pipefail
script="$(cd "$(dirname "$0")" && pwd)/poll-vm.sh"
test_root=$(mktemp -d)
trap 'rm -rf -- "$test_root"' EXIT
mkdir -p "$test_root/bin" "$test_root/stack/back"
export POLL_DOCKER_CALLS="$test_root/docker-calls"
cat > "$test_root/bin/docker" <<'MOCK'
#!/usr/bin/env bash
printf 'called\n' >> "$POLL_DOCKER_CALLS"
exit 1
MOCK
chmod +x "$test_root/bin/docker"
export PATH="$test_root/bin:$PATH"
git init --bare "$test_root/origin.git" >/dev/null 2>&1
cd "$test_root/stack"
git init -b main >/dev/null
git config user.name Fixture
git config user.email fixture@example.invalid
printf '.deploy/\n' > .gitignore
printf 'initial\n' > back/api.txt
git add .
git commit -m fixture >/dev/null
git remote add origin "$test_root/origin.git"
git push -u origin main >/dev/null 2>&1
base=$(git rev-parse HEAD)
mkdir -p .deploy docs badges
printf 'DEPLOYED_REVISION=%s\n' "$base" > .deploy/current.env
printf 'documentation\n' > README.md
printf 'guide\n' > docs/guide.md
printf '<svg/>\n' > badges/test.svg
git add .
git commit -m documentation >/dev/null
git push origin main >/dev/null 2>&1
bash "$script" "$PWD" > "$test_root/doc-output"
grep -q 'Somente documentacao' "$test_root/doc-output"
[[ ! -e "$POLL_DOCKER_CALLS" ]]
grep -Fxq "DEPLOYED_REVISION=$base" .deploy/current.env

# Markdown dentro da aplicação é conteúdo potencial de runtime, não documentação.
mkdir -p front/public
printf 'runtime content\n' > front/public/help.md
git add .
git commit -m application >/dev/null
git push origin main >/dev/null 2>&1
bash "$script" "$PWD" > "$test_root/app-output"
grep -q 'Aguardando imagem aprovada' "$test_root/app-output"
[[ -s "$POLL_DOCKER_CALLS" ]]

# Uma revisão-base ausente não pode autorizar o salto da verificação de imagens.
rm "$POLL_DOCKER_CALLS"
printf 'DEPLOYED_REVISION=ffffffffffffffffffffffffffffffffffffffff\n' > .deploy/current.env
bash "$script" "$PWD" > "$test_root/unknown-output"
grep -q 'Aguardando imagem aprovada' "$test_root/unknown-output"
[[ -s "$POLL_DOCKER_CALLS" ]]
echo 'Poller: documentação, conteúdo de runtime e base desconhecida verificados.'
