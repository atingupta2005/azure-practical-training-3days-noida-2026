# Read-only guard for M05/M06. Run before mutations.
$ErrorActionPreference='Stop'
. "$PSScriptRoot/learner-day01.ps1"
. "$PSScriptRoot/learner-days-2-and-3.ps1"
foreach($value in @($Subscription,$Tenant,$RG,$App,$AppUrl,$QaRG,$QaApp,$Storage,$Container,$SqlServer,$Db,$Vault)){if(!$value -or $value -eq 'REPLACE'){throw 'Incomplete worksheet'}}
$ctx=az account show -o json | ConvertFrom-Json
if($LASTEXITCODE -ne 0 -or $ctx.id -ne $Subscription -or $ctx.tenantId -ne $Tenant){throw 'Wrong Azure context'}
if($App -eq $QaApp){throw 'Day 1 App Service and QA App Service must be separate'}
$expectedId="/subscriptions/$Subscription/resourceGroups/$RG/providers/Microsoft.Web/sites/$App"
$appObject=az webapp show -g $RG -n $App -o json | ConvertFrom-Json
if($LASTEXITCODE -ne 0 -or $appObject.id -ne $expectedId -or !$appObject.httpsOnly -or "https://$($appObject.defaultHostName)" -ne $AppUrl -or !$appObject.identity.principalId){throw 'Wrong Day 1 app, hostname or identity'}
Write-Host 'PASS: assigned Day 1 target. Trainer must independently confirm data resource ownership.'
