$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$project = Join-Path $root 'WarehouseCrm.csproj'
$publishDir = Join-Path $root 'publish'
$dotnet = Get-Command dotnet -ErrorAction SilentlyContinue

if (-not $dotnet) {
  throw 'dotnet SDK 8.0+ not found in PATH.'
}

if (Test-Path $publishDir) {
  Remove-Item -LiteralPath $publishDir -Recurse -Force
}

& $dotnet.Source publish $project -c Release -o $publishDir /p:UseAppHost=false

if ($LASTEXITCODE -ne 0) {
  throw "Build failed with exit code $LASTEXITCODE."
}

Write-Host "Published: $publishDir"
