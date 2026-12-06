[CmdletBinding()]
param([switch]$SkipRestore)
$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot
Push-Location $repoRoot
try {
    if (-not $SkipRestore) {
        dotnet restore Mimo.slnx --locked-mode
        if ($LASTEXITCODE -ne 0) { throw 'Restore failed.' }
    }
    dotnet build Mimo.slnx -c Release --no-restore
    if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }
    dotnet test Mimo.slnx -c Release --no-build --no-restore --logger trx --results-directory artifacts/test-results
    if ($LASTEXITCODE -ne 0) { throw 'Tests failed.' }
} finally { Pop-Location }
