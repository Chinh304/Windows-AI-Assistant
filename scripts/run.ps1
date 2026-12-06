[CmdletBinding()]
param([switch]$Panel)
$ErrorActionPreference = 'Stop'
$project = Join-Path (Split-Path -Parent $PSScriptRoot) 'src/Mimo.App/Mimo.App.csproj'
if ($Panel) { dotnet run --project $project -- --panel }
else { dotnet run --project $project }
exit $LASTEXITCODE
