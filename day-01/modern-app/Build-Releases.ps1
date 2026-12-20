$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    $out = Join-Path $PSScriptRoot 'publish'
    $artifacts = Join-Path $PSScriptRoot 'artifacts'
    New-Item -ItemType Directory -Path $artifacts -Force | Out-Null
    if (Test-Path $out) { Remove-Item $out -Recurse -Force } # generated publish directory only
    dotnet publish OrderDesk.csproj -c Release -o $out
    if ($LASTEXITCODE -ne 0) { throw 'dotnet publish failed' }
    # Write distinct file sizes & timestamps so Azure Kudu/OneDeploy always detects upgrades and rollbacks (v1 <-> v2).
    [System.IO.File]::WriteAllText((Join-Path $out 'release.txt'), 'v1')
    $zip1 = Join-Path $artifacts 'orderdesk-v1.zip'
    Compress-Archive -Path (Join-Path $out '*') -DestinationPath $zip1 -Force
    Get-FileHash $zip1 -Algorithm SHA256

    Start-Sleep -Seconds 3
    [System.IO.File]::WriteAllText((Join-Path $out 'release.txt'), "v2`r`n")
    $zip2 = Join-Path $artifacts 'orderdesk-v2.zip'
    Compress-Archive -Path (Join-Path $out '*') -DestinationPath $zip2 -Force
    Get-FileHash $zip2 -Algorithm SHA256
} finally { Pop-Location }
