$ErrorActionPreference = 'Stop'

param(
  [string]$Configuration = 'Debug',
  [int]$Port = 5000,
  [string]$ConnectionString = 'Host=127.0.0.1;Port=5432;Database=warehouse_crm;Username=warehouse_crm;Password=warehouse_crm;Pooling=true',
  [switch]$StartDockerPostgres,
  [switch]$NoBrowser
)

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$project = Join-Path $root 'WarehouseCrm.csproj'
$bootstrap = Join-Path $root 'client_crm_data.json'
$dotnet = Get-Command dotnet -ErrorAction SilentlyContinue

if (-not $dotnet) {
  throw 'dotnet SDK 8.0+ not found in PATH.'
}

if ($StartDockerPostgres) {
  $docker = Get-Command docker -ErrorAction SilentlyContinue
  if (-not $docker) {
    throw 'docker not found in PATH. Install Docker Desktop or run PostgreSQL locally.'
  }

  Push-Location $root
  try {
    & $docker.Source compose up -d postgres
    if ($LASTEXITCODE -ne 0) {
      throw "docker compose up -d postgres failed with exit code $LASTEXITCODE."
    }
  }
  finally {
    Pop-Location
  }
}

$env:WAREHOUSE_CRM_CONNECTION_STRING = $ConnectionString
$env:WAREHOUSE_CRM_PORT = [string]$Port
$env:WAREHOUSE_CRM_PUBLIC_URL = "http://127.0.0.1:$Port"
$env:WAREHOUSE_CRM_BOOTSTRAP_FILE = $bootstrap

if ($NoBrowser) {
  $env:WAREHOUSE_CRM_NO_BROWSER = '1'
}
else {
  $env:WAREHOUSE_CRM_NO_BROWSER = '0'
}

Write-Host "Starting Warehouse CRM locally on http://127.0.0.1:$Port"
Write-Host "Connection string: $ConnectionString"

Push-Location $root
try {
  & $dotnet.Source run --project $project --configuration $Configuration
  if ($LASTEXITCODE -ne 0) {
    throw "dotnet run failed with exit code $LASTEXITCODE."
  }
}
finally {
  Pop-Location
}
