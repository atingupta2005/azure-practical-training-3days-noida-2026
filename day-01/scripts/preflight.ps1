# Read-only checks. Run in workstation PowerShell after M01 authentication.
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/learner-env.ps1"
foreach ($name in @('Subscription','Tenant','RG','Region','VNet','TargetVM','App','Nsg','PracticeVNet','PracticeCIDR','PracticeSubnetCIDR','ScratchRG','TargetSubnet','ProbeCIDR','TargetIP','DnsZone','TargetDNS','DeniedRG','IdentityStorage','NewSubnetCIDR','AppUrl')) {
  $value = Get-Variable -Name $name -ValueOnly
  if ([string]::IsNullOrWhiteSpace($value) -or $value -eq 'REPLACE') { throw "Missing approved value: $name" }
}
$actual = az account show --query id -o tsv
if ($LASTEXITCODE -ne 0 -or $actual -ne $Subscription) { throw 'Azure CLI subscription mismatch' }
$actualTenant = az account show --query tenantId -o tsv
if ($LASTEXITCODE -ne 0 -or $actualTenant -ne $Tenant) { throw 'Azure CLI tenant mismatch' }
if ($TargetDNS -ne "orderdesk.$DnsZone") { throw 'DNS name mismatch' }
if ($AppUrl -notmatch '^https://[^/]+$') { throw 'AppUrl must be HTTPS origin without trailing slash' }
$ctx = Get-AzContext
if ($ctx.Subscription.Id -ne $Subscription -or $ctx.Tenant.Id -ne $Tenant) { throw 'Az PowerShell context mismatch' }
az group show -n $RG --query id -o tsv
if ($LASTEXITCODE -ne 0) { throw 'Assigned group unavailable' }
$actualHost = az webapp show -g $RG -n $App --query defaultHostName -o tsv
if ($LASTEXITCODE -ne 0 -or "https://$actualHost" -ne $AppUrl) { throw 'Assigned App Service hostname mismatch or unavailable' }
Write-Host 'Context and assigned App Service hostname checks passed; trainer must still verify write permissions and topology.' 
