[CmdletBinding()]
param()
$ErrorActionPreference='Stop'
. "$PSScriptRoot/learner-day01.ps1"
. "$PSScriptRoot/learner-days-2-and-3.ps1"
foreach ($v in @($Subscription,$Tenant,$QaRG,$QaApp,$QaUrl)) { if (!$v -or $v -eq 'REPLACE' -or $v -eq 'PENDING_AFTER_M07') { throw 'Worksheet incomplete' } }
$ctx = az account show -o json | ConvertFrom-Json
if ($LASTEXITCODE -ne 0 -or $ctx.id -ne $Subscription -or $ctx.tenantId -ne $Tenant) { throw 'Wrong Azure context' }
$expectedId = "/subscriptions/$Subscription/resourceGroups/$QaRG/providers/Microsoft.Web/sites/$QaApp"
$app = az webapp show -g $QaRG -n $QaApp -o json | ConvertFrom-Json
if ($LASTEXITCODE -ne 0 -or $app.id -ne $expectedId -or !$app.httpsOnly -or $app.tags.environment -ne 'training-qa' -or "https://$($app.defaultHostName)" -ne $QaUrl -or !$app.identity.principalId) { throw 'Wrong QA app, tag, hostname or identity' }
if ($QaApp -eq $App) { throw 'QA App Service must differ from Day 1 App Service' }
Write-Host "Verified QA target: $QaRG / $QaApp"
