param([switch]$CheckOnly)
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$repository = 'jardimdesoftware/horamais'

function Read-GitHubJson([string]$Path) {
    $response = gh api -H 'X-GitHub-Api-Version: 2026-03-10' $Path
    if ($LASTEXITCODE -ne 0) { throw "Falha ao consultar $Path" }
    return $response | ConvertFrom-Json -ErrorAction Stop
}

$repo = Read-GitHubJson "repos/$repository"
$branch = Read-GitHubJson "repos/$repository/branches/main"
if ($CheckOnly) {
    [pscustomobject]@{
        Repository = $repository
        CanConfigure = $repo.permissions.admin
        Homepage = $repo.homepage
        MainProtected = $branch.protected
        ChangesApplied = $false
    }
    return
}
if (-not $repo.permissions.admin) {
    throw 'A conta autenticada não tem ADMIN. Nenhuma configuração foi alterada.'
}
if ($branch.protected) {
    throw 'main já possui proteção. Revise a política existente antes de substituí-la.'
}

$policy = Join-Path $PSScriptRoot 'main-protection.json'
gh api -H 'X-GitHub-Api-Version: 2026-03-10' --method PUT "repos/$repository/branches/main/protection" --input $policy --silent
if ($LASTEXITCODE -ne 0) { throw 'Não foi possível aplicar a proteção da main.' }
gh api -H 'X-GitHub-Api-Version: 2026-03-10' --method PATCH "repos/$repository" -f 'homepage=https://horamais.me' --silent
if ($LASTEXITCODE -ne 0) { throw 'A proteção foi aplicada, mas o homepage ainda precisa ser corrigido.' }

$updatedRepo = Read-GitHubJson "repos/$repository"
$updatedBranch = Read-GitHubJson "repos/$repository/branches/main"
if (-not $updatedBranch.protected -or $updatedRepo.homepage -ne 'https://horamais.me') {
    throw 'A leitura final não confirmou todas as configurações.'
}
Write-Output 'main protegida e homepage corrigido, com leitura final confirmada.'
