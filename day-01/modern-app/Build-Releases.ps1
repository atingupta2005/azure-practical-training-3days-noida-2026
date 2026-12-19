$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    $out = Join-Path $PSScriptRoot 'publish'
    $artifacts = Join-Path $PSScriptRoot 'artifacts'
    New-Item -ItemType Directory -Path $artifacts -Force | Out-Null
    if (Test-Path $out) { Remove-Item $out -Recurse -Force } # generated publish directory only
    dotnet publish OrderDesk.csproj -c Release -o $out
    if ($LASTEXITCODE -ne 0) { throw 'dotnet publish failed' }
    foreach ($version in 'v1','v2') {
        Set-Content (Join-Path $out 'release.txt') $version -Encoding utf8
        $zip = Join-Path $artifacts "orderdesk-$version.zip"
        Compress-Archive -Path (Join-Path $out '*') -DestinationPath $zip -Force
        Get-FileHash $zip -Algorithm SHA256
    }
} finally { Pop-Location }
