[CmdletBinding()]
param()
$ErrorActionPreference = 'Stop'
$project = Join-Path (Split-Path -Parent $PSScriptRoot) 'src/Mimo.App/Mimo.App.csproj'
dotnet run --project $project
exit $LASTEXITCODE
