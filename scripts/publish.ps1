[CmdletBinding()]
param()
$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot
dotnet publish (Join-Path $repoRoot 'src/Mimo.App/Mimo.App.csproj') -c Release -r win-x64 --self-contained true -o (Join-Path $repoRoot 'artifacts/publish/win-x64')
if ($LASTEXITCODE -ne 0) { throw 'Publish failed.' }
