$ErrorActionPreference='Stop'
Push-Location $PSScriptRoot
try {
  if (Test-Path publish) {Remove-Item publish -Recurse -Force}
  dotnet publish OrderDesk.csproj -c Release -o publish
  if ($LASTEXITCODE -ne 0) {throw 'Build failed'}
  Compress-Archive -Path publish/* -DestinationPath orderdesk-v3.zip -Force
  Get-FileHash orderdesk-v3.zip -Algorithm SHA256
} finally {Pop-Location}
