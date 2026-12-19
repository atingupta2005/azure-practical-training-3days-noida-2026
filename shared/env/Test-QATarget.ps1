[CmdletBinding()]
param()
$ErrorActionPreference='Stop'
$root = Split-Path $PSScriptRoot -Parent
. "$root/day-02/learner-day01.ps1"
. "$root/day-02/learner-day23.ps1"
foreach ($v in @($Subscription,$Tenant,$QaRG,$QaApp,$QaUrl)) { if (!$v -or $v -eq 'REPLACE' -or $v -eq 'PENDING_AFTER_M07') { throw 'Worksheet incomplete' } }
$ctx = az account show -o json | ConvertFrom-Json
if ($LASTEXITCODE -ne 0 -or $ctx.id -ne $Subscription -or $ctx.tenantId -ne $Tenant) { throw 'Wrong Azure context' }
$expectedId = "/subscriptions/$Subscription/resourceGroups/$QaRG/providers/Microsoft.Web/sites/$QaApp"
$app = az webapp show -g $QaRG -n $QaApp -o json | ConvertFrom-Json
if ($LASTEXITCODE -ne 0 -or $app.id -ne $expectedId -or !$app.httpsOnly -or $app.tags.environment -ne 'training-qa' -or "https://$($app.defaultHostName)" -ne $QaUrl -or !$app.identity.principalId) { throw 'Wrong QA app, tag, hostname or identity' }
if ($QaApp -eq $App -or $QaRG -eq $RG) { throw 'QA must be separate from Day 1 app and RG' }
Write-Host "Verified QA target: $QaRG / $QaApp"
