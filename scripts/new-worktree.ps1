[CmdletBinding()]
param([Parameter(Mandatory)][ValidatePattern('^[a-z0-9][a-z0-9-]{2,60}$')][string]$Name)
$ErrorActionPreference = 'Stop'
$commonDir = git -C (Split-Path -Parent $PSScriptRoot) rev-parse --path-format=absolute --git-common-dir
if ($LASTEXITCODE -ne 0) { throw 'Not inside a Git repository.' }
$repoRoot = Split-Path -Parent ([System.IO.Path]::GetFullPath($commonDir.Trim()))
$target = Join-Path $repoRoot ".worktrees/$Name"
if (Test-Path -LiteralPath $target) { throw "Worktree path already exists: $target" }
git -C $repoRoot worktree add -b "codex/$Name" $target main
if ($LASTEXITCODE -ne 0) { throw 'Could not create worktree.' }
Write-Output "Worktree: $target"
