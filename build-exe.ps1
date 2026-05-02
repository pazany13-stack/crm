$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$outputDir = Join-Path $root 'dist-win'
$outputExe = Join-Path $outputDir 'warehouse_crm.exe'
$outputDataFile = Join-Path $outputDir 'client_crm_data.json'
$assetsDir = Join-Path $root 'assets'
$outputAssetsDir = Join-Path $outputDir 'assets'
$preservedDataFile = Join-Path $root 'client_crm_data.preserved.tmp.json'
$compiler = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$sharedLibDir = Join-Path $env:USERPROFILE 'Documents\Codex\2026-04-28\files-mentioned-by-the-user-warehouse\lib'
$npgsql = Join-Path $sharedLibDir 'Npgsql.dll'
$tasksExt = Join-Path $sharedLibDir 'System.Threading.Tasks.Extensions.dll'

if (-not (Test-Path $compiler)) {
  throw "C# compiler not found: $compiler"
}

foreach ($dependency in @($npgsql, $tasksExt)) {
  if (-not (Test-Path $dependency)) {
    throw "Required dependency not found: $dependency"
  }
}

if (Test-Path $preservedDataFile) {
  Remove-Item -LiteralPath $preservedDataFile -Force
}

if (Test-Path $outputDataFile) {
  Copy-Item -LiteralPath $outputDataFile -Destination $preservedDataFile
}

try {
  if (Test-Path $outputDir) {
    Remove-Item -LiteralPath $outputDir -Recurse -Force
  }

  New-Item -ItemType Directory -Path $outputDir | Out-Null

  & $compiler `
    /nologo `
    /target:exe `
    /out:$outputExe `
    /r:System.Web.dll `
    /r:System.Web.Extensions.dll `
    /r:System.Data.dll `
    /r:$npgsql `
    /r:$tasksExt `
    (Join-Path $root 'Program.cs') `
    (Join-Path $root 'Models.cs') `
    (Join-Path $root 'Rendering.cs') `
    (Join-Path $root 'PostgresDocumentStore.cs')

  if ($LASTEXITCODE -ne 0) {
    throw "Build failed with exit code $LASTEXITCODE."
  }

  Copy-Item -LiteralPath $npgsql -Destination (Join-Path $outputDir 'Npgsql.dll')
  Copy-Item -LiteralPath $tasksExt -Destination (Join-Path $outputDir 'System.Threading.Tasks.Extensions.dll')
  Copy-Item -LiteralPath (Join-Path $root 'start.cmd') -Destination (Join-Path $outputDir 'start.cmd')
  if (Test-Path $assetsDir) {
    Copy-Item -LiteralPath $assetsDir -Destination $outputAssetsDir -Recurse
  }

  $bootstrap = Join-Path $root 'client_crm_data.json'
  if (Test-Path $preservedDataFile) {
    Move-Item -LiteralPath $preservedDataFile -Destination $outputDataFile
  } elseif (Test-Path $bootstrap) {
    Copy-Item -LiteralPath $bootstrap -Destination $outputDataFile
  }

  Write-Host "Built: $outputExe"
} finally {
  if (Test-Path $preservedDataFile) {
    if (-not (Test-Path $outputDir)) {
      New-Item -ItemType Directory -Path $outputDir | Out-Null
    }

    if (-not (Test-Path $outputDataFile)) {
      Move-Item -LiteralPath $preservedDataFile -Destination $outputDataFile
    } else {
      Remove-Item -LiteralPath $preservedDataFile -Force
    }
  }
}
