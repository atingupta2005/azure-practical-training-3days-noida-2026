[Course Overview](../README.md) · [Day 1](../day-01/) · [Day 2](../day-02/) · [Day 3](../day-03/) · [Shared Tools](../shared/)

# Azure Practical Training | Day 01

Foundations and application deployment • 7 hours (excluding breaks)

## Start here

**Execution map:** Day 1: verify workstation PowerShell 7 and Az CLI/Az context; probe VM for DNS/TCP/HTTP; target Windows PowerShell 5.1 for IMDS/IIS. Keep exact assigned variables.
Use PowerShell 7 on the workstation; use Windows PowerShell 5.1 on the prepared IIS host. Run each fenced command block separately and wait for its expected result. Return to the workstation terminal for Azure management commands. Trainer supplies `learner-env.ps1` derived from [the template](scripts/learner-env.template.ps1). Never share credentials or tokens. Run `./scripts/preflight.ps1` immediately after both Azure CLI and Az PowerShell sign-ins in M01 step 1, before any resource write. On a probe or IIS host use only the separately approved machine-specific values. Stop after unexpected errors; ask trainer before changing configuration. Do not run optional or advanced tasks during the core session.

## At-a-glance execution checkpoints

Use this as a navigation aid during the existing four labs, not as an extra exercise.

| Module | Execution location | Evidence to retain | Stop / ask trainer when |
|---|---|---|---|
| M01 | Workstation / Portal | Assigned context, NSG ID, merged tag, cost view or estimate | Any context mismatch or unauthorized write |
| M02 | Workstation → probe VM | DNS/TCP/HTTP before deny, during deny and after restoration | Recovery incomplete or unexpected target |
| M03 | Workstation → target VM | Allowed and denied management access; authorized blob read | Unexpected access or token exposure |
| M04 | Workstation → IIS host | V1, V2 and restored V1 on both hosting paths | Wrong artifact, failed validation or rollback |


## Contents
- [M01 Fundamentals](#lab-m01)
- [M02 Networking](#lab-m02)
- [M03 Identity and access](#lab-m03)
- [M04 Hosting](#lab-m04)

## Scenario
OrderDesk is a small order-tracking application. Today we manage Azure resources, configure an isolated network and identity, and deploy two release versions to managed hosting and a prepared IIS server. No SQL or Blob integration in the application today. The identity proof uses a separate trainer-prepared blob.

<a id="lab-m01"></a>

## M01 — Azure fundamentals (60 min total)

### Key concepts
A tenant is an identity directory; a subscription is a resource and billing boundary; a resource group is a management container. Portal, CLI and Az PowerShell all operate on Azure Resource Manager. Tags organize resources but do not grant permissions.

**Required practical:** create resources; use Portal, CLI and PowerShell; review costs. Practical block 42 min (including verification).

### Starting point
Trainer-provided learner-env.ps1, assigned Azure identity, approved subscription. All commands in workstation PowerShell. Replace no values without trainer approval.

### 1. Select and verify context
```powershell
. ./scripts/learner-env.ps1
foreach ($name in @('Subscription','Tenant','RG','ScratchRG','Region','Nsg')) {
  $value = Get-Variable -Name $name -ValueOnly -ErrorAction Stop
  if ([string]::IsNullOrWhiteSpace($value) -or $value -eq 'REPLACE') { throw "Missing assigned value: $name" }
}
az login --tenant $Tenant
if ($LASTEXITCODE -ne 0) { throw "Login failed" }
az account set --subscription $Subscription
if ($LASTEXITCODE -ne 0) { throw "Context selection failed" }
az account show --query '{subscription:id,tenant:tenantId}' -o table
if ($LASTEXITCODE -ne 0) { throw "Account lookup failed" }
$activeSub = az account show --query id -o tsv
if ($LASTEXITCODE -ne 0 -or $activeSub -ne $Subscription) { throw "Subscription mismatch" }
$activeTenant = az account show --query tenantId -o tsv
if ($LASTEXITCODE -ne 0 -or $activeTenant -ne $Tenant) { throw "Tenant mismatch" }
```
Stop if any CLI command reports an error (`$LASTEXITCODE` nonzero immediately after the command). Do not continue after a failed login or context selection. Dot-sourcing loads approved resource names into the current session. `--tenant` selects the directory; `--subscription` selects the target subscription. Expected: assigned IDs. Stop on mismatch.

Before any resource write, sign in to Az PowerShell and check both contexts:
```powershell
Connect-AzAccount -Tenant $Tenant -ErrorAction Stop
Set-AzContext -Subscription $Subscription -ErrorAction Stop
./scripts/preflight.ps1
```
Expected: context and assigned App Service hostname checks passed. This requires the trainer-prepared resource group and web app. Stop if either context or target differs.

### 2. Inspect and create a resource
In Portal, open the assigned resource group, examine its region, tags, resource list. If trainer confirms RG creation rights, create the assigned scratch group via Portal (Resource groups → Create → selected subscription/region/name). If not, open the trainer-precreated scratch group. Do not try to bypass permissions.
```powershell
az group show -n $ScratchRG --query id -o tsv
if ($LASTEXITCODE -ne 0) { throw "Scratch group unavailable" }
$existingNsg = az network nsg list -g $RG --query "[?name=='$Nsg'].name" -o tsv
if ($LASTEXITCODE -ne 0 -or $existingNsg) { throw 'NSG name not verified unused; trainer review or documented fallback required' }
az network nsg create -g $RG -n $Nsg -l $Region --tags purpose=training
if ($LASTEXITCODE -ne 0) { throw "NSG creation failed" }
az network nsg show -g $RG -n $Nsg --query id -o tsv
if ($LASTEXITCODE -ne 0) { throw "NSG verification failed" }
```
`-g` identifies the authorized group, `-n` the unique name, `-l` region. NSG is the actual resource you create and retain for M02. Expected: resource IDs and NSG provisioning succeeded. If trainer has precreated fallback, inspect and record that creation was deferred.

### 3. Inspect with Azure PowerShell
```powershell
./scripts/preflight.ps1
Get-AzResourceGroup -Name $RG
Get-AzResource -ResourceGroupName $RG | Select-Object Name,ResourceType
```
The Az module uses its own login/context; the CLI login does not automatically select it. Expected: same resource group and NSG. Compare Portal/CLI/PowerShell views.

### 4. Verify both contexts and apply a resource tag using Az PowerShell
From the Day 1 folder run:
```powershell
./scripts/preflight.ps1
```
Expected: context checks passed. This does not guarantee write permissions. Stop if it reports a mismatch.

```powershell
$resource = Get-AzResource -ResourceGroupName $RG -Name $Nsg -ResourceType Microsoft.Network/networkSecurityGroups -ErrorAction Stop
if (-not $resource.ResourceId) { throw "NSG not found" }
Update-AzTag -ResourceId $resource.ResourceId -Tag @{lab='day01'} -Operation Merge -ErrorAction Stop
(Get-AzResource -ResourceId $resource.ResourceId).Tags
```
Merge preserves other tags and adds or updates the specified tag. Expected: `lab=day01`. Confirm the NSG resource ID before applying. Portal: refresh the Tags blade and verify the same value.

### 5. Review costs
Open Cost Management at the permitted scope; inspect resource or group costs if available. If billing permissions or reporting delay prevent it, use trainer-provided estimate for actual region/SKUs and hours. Identify one fixed running resource and one usage-based resource. A budget alert is not a hard spending cap.

### Checkpoint
Show NSG resource ID and cost view/estimate. Retain NSG, all assigned resources and scratch group for trainer cleanup. Do not delete anything yet.


---

<a id="lab-m02"></a>

## M02 — Azure networking (90 min total)

![Lab architecture](assets/network-map.png)


### Key concepts
A VNet defines private address space. A subnet divides it; CIDR expresses a range of IPs. An NSG filters traffic by direction, protocol, source, destination and priority. DNS translates names to addresses; successful DNS alone does not prove TCP or HTTP works.

**Required practical:** VNet, subnets, NSG, DNS and connectivity diagnosis. Practical block 63 min. Workstation PowerShell unless probe VM specified.

### 1. Create a practice VNet and inspect the prepared network
The practice VNet is deliberately separate from the working probe/target topology. Trainer must confirm the assigned practice name is unused and CIDRs are approved. No peering or VM creation is needed.
```powershell
./scripts/preflight.ps1
$practiceMatches = az network vnet list -g $RG --query "[?name=='$PracticeVNet'].name" -o tsv
if ($LASTEXITCODE -ne 0 -or $practiceMatches) { throw 'Cannot verify unused practice VNet name; trainer review required' }
az network vnet create -g $RG -n $PracticeVNet -l $Region --address-prefixes $PracticeCIDR --subnet-name practice --subnet-prefixes $PracticeSubnetCIDR
if ($LASTEXITCODE -ne 0) { throw "Network operation failed; stop and consult trainer" }
az network vnet show -g $RG -n $PracticeVNet --query '{name:name,prefixes:addressSpace.addressPrefixes,subnets:subnets[].name}' -o json
```
Expected: assigned practice VNet and `practice` subnet. This demonstrates actual VNet creation without altering the running topology. Keep it for trainer cleanup. If creation is restricted, trainer assists and records the limitation.

Now inspect the prepared working VNet and add the assigned QA subnet.
```powershell
az network vnet show -g $RG -n $VNet --query addressSpace.addressPrefixes -o tsv
if ($LASTEXITCODE -ne 0) { throw 'Assigned working VNet unavailable' }
az network vnet subnet list -g $RG --vnet-name $VNet -o table
if ($LASTEXITCODE -ne 0) { throw 'Cannot inspect assigned subnets' }
$existingQaSubnet = az network vnet subnet list -g $RG --vnet-name $VNet --query "[?name=='qa-lab'].name" -o tsv
if ($LASTEXITCODE -ne 0 -or $existingQaSubnet) { throw 'qa-lab is not verified unused; stop before modifying an existing subnet' }
# Trainer confirms the approved CIDR belongs to this VNet and does not overlap existing subnets.
az network vnet subnet create -g $RG --vnet-name $VNet -n qa-lab --address-prefixes $NewSubnetCIDR
if ($LASTEXITCODE -ne 0) { throw "Network operation failed; stop and consult trainer" }
```
VNet defines the address boundary; subnet is a smaller non-overlapping range. Trainer verifies the new CIDR is reserved for you and inside the VNet. Expected: qa-lab appears in subnet list. Do not resize or delete existing subnets.

### 2. Configure DNS (workstation) and check baseline (probe VM)
Trainer provides a dedicated private DNS zone linked to the learner VNet, with an approved zone name and unused `orderdesk` record. The link and zone are prepared, not additional learner exercises.
```powershell
$existingDnsRecord = az network private-dns record-set a list -g $RG -z $DnsZone --query "[?name=='orderdesk'].name" -o tsv
if ($LASTEXITCODE -ne 0 -or $existingDnsRecord) { throw 'OrderDesk DNS record not verified unused; trainer must review before writing' }
az network private-dns record-set a add-record -g $RG -z $DnsZone -n orderdesk -a $TargetIP
if ($LASTEXITCODE -ne 0) { throw "DNS creation failed" }
az network private-dns record-set a show -g $RG -z $DnsZone -n orderdesk --query aRecords -o table
```
`-z` selects the private zone, `-n` the relative record, and `-a` the target private IPv4 address. Expected: one record matching the target IP. `$TargetDNS` must equal `orderdesk.$DnsZone`. If the zone uses a custom resolver, the trainer must prevalidate forwarding. Do not alter shared DNS settings. If a stale record exists, stop and ask the trainer; do not add a second IP.

**On the prepared probe VM:**
In probe PowerShell, dot-source the approved `probe-values.ps1` (when supplied by the private package generator), or enter the trainer-supplied target DNS and IP variables. Verify the VM name against your private worksheet. Do not copy Azure credentials to the probe.
```powershell
Resolve-DnsName $TargetDNS
Test-NetConnection $TargetIP -Port 80
Invoke-WebRequest "http://$TargetDNS/" -UseBasicParsing | Select-Object StatusCode
```
DNS maps hostname to address; port test checks TCP only; HTTP response checks application-level reachability. Expected: target private address, TcpTestSucceeded True, HTTP 200. Stop if baseline fails.

### 3. Configure NSG from workstation
Record the existing subnet association before changing it. If it is not empty or the designated lab NSG, stop for trainer review.
```powershell
./scripts/preflight.ps1
$OriginalNsgId = az network vnet subnet show -g $RG --vnet-name $VNet -n $TargetSubnet --query networkSecurityGroup.id -o tsv
if ($LASTEXITCODE -ne 0) { throw "Cannot inspect subnet association" }
$OriginalNsgId
$ExpectedNsgId = "/subscriptions/$Subscription/resourceGroups/$RG/providers/Microsoft.Network/networkSecurityGroups/$Nsg"
if ($OriginalNsgId -and $OriginalNsgId -ne $ExpectedNsgId) { throw "Unexpected existing NSG; stop" }
```
Trainer retains this value for exact restoration if required.
```powershell
$namedRules = az network nsg rule list -g $RG --nsg-name $Nsg --query "[?name=='allow-probe-http' || name=='deny-probe-http'].name" -o tsv
if ($LASTEXITCODE -ne 0 -or $namedRules) { throw 'Reserved training rules not verified unused; trainer review required' }
az network nsg rule create -g $RG --nsg-name $Nsg -n allow-probe-http --priority 200 --source-address-prefixes $ProbeCIDR --destination-address-prefixes $TargetIP --destination-port-ranges 80 --source-port-ranges '*' --protocol Tcp --access Allow --direction Inbound
if ($LASTEXITCODE -ne 0) { throw "NSG rule creation failed" }
az network vnet subnet update -g $RG --vnet-name $VNet -n $TargetSubnet --network-security-group $Nsg
if ($LASTEXITCODE -ne 0) { throw "Network operation failed; stop and consult trainer" }
```
Priority lower number wins. Source CIDR is the approved probe subnet; destination is only the target VM. Confirm trainer has approved subnet association and no management impact before executing. Recheck probe HTTP. Default VNet allow rule is why an explicit higher-priority deny is used below.

### 4. Deliberate connectivity failure and recovery
```powershell
az network nsg rule create -g $RG --nsg-name $Nsg -n deny-probe-http --priority 100 --source-address-prefixes $ProbeCIDR --destination-address-prefixes $TargetIP --destination-port-ranges 80 --source-port-ranges '*' --protocol Tcp --access Deny --direction Inbound
if ($LASTEXITCODE -ne 0) { throw "NSG rule creation failed" }
az network nsg rule list -g $RG --nsg-name $Nsg -o table
```
Predict what happens. On probe, repeat DNS and a fresh TCP port test (existing connections may persist). Expected: DNS still resolves, new TCP connection fails after rule propagation. If not, check effective rules, target subnet and source address with trainer. Restore immediately from workstation:
```powershell
./scripts/preflight.ps1
# Verify this is the exact temporary deny created in step 4; trainer handles any mismatch.
$denyRule = az network nsg rule show -g $RG --nsg-name $Nsg -n deny-probe-http -o json | ConvertFrom-Json
if ($LASTEXITCODE -ne 0 -or !$denyRule) { throw 'Cannot inspect temporary deny; trainer recovery required' }
function Test-LabRuleValue($single,$multiple,[string]$expected) {
    $values = @(@($single) + @($multiple) | Where-Object { $_ -ne $null -and "$_" -ne '' } | Select-Object -Unique)
    return ($values.Count -eq 1 -and "$($values[0])" -eq $expected)
}
if ($denyRule.priority -ne 100 -or $denyRule.access -ne 'Deny' -or $denyRule.direction -ne 'Inbound' -or $denyRule.protocol -ne 'Tcp' -or !(Test-LabRuleValue $denyRule.sourceAddressPrefix $denyRule.sourceAddressPrefixes $ProbeCIDR) -or !(Test-LabRuleValue $denyRule.destinationAddressPrefix $denyRule.destinationAddressPrefixes $TargetIP) -or !(Test-LabRuleValue $denyRule.destinationPortRange $denyRule.destinationPortRanges '80') -or !(Test-LabRuleValue $denyRule.sourcePortRange $denyRule.sourcePortRanges '*')) { throw 'Rule does not match approved experiment; trainer recovery required' }
az network nsg rule delete -g $RG --nsg-name $Nsg -n deny-probe-http
if ($LASTEXITCODE -ne 0) { throw "Network operation failed; stop and consult trainer" }
```
On probe, repeat TCP and HTTP; expected True and 200. Record three states. If the terminal closes or the deny rule cannot be removed, inform the trainer immediately; the trainer must verify the assigned NSG, remove only `deny-probe-http`, and confirm a fresh TCP connection plus HTTP response before continuing. Retain approved NSG association. Trainer restores baseline if any issue remains.


---

<a id="lab-m03"></a>

## M03 — Identity and access (90 min total)

![Lab architecture](assets/identity-map.png)


### Key concepts
Authentication verifies identity; authorization decides permitted actions. RBAC combines principal, role and scope. A managed identity obtains tokens without a stored application password. A management-plane Contributor role does not automatically allow reading blob contents.

**Required practical:** Entra ID, RBAC, managed identity; authorized/denied access. Practical block 63 min.

### 1. Identify principal and verify access (workstation)
```powershell
./scripts/preflight.ps1
az account show --query '{user:user.name,tenant:tenantId}' -o table
az group show -n $RG --query id -o tsv
if ($LASTEXITCODE -ne 0) { throw 'Assigned group read failed; stop' }
# Trainer has independently verified this denied RG exists.
az group show -n $DeniedRG --query id -o tsv
$deniedExit = $LASTEXITCODE
if ($deniedExit -eq 0) { throw 'HOLD: denied group unexpectedly readable; trainer must review role scope' }
```
First command identifies signed-in identity; second verifies permitted read. Third is the intentional negative test on trainer-designated isolated RG: expect authorization failure (or hidden/not found response). A nonzero exit alone is insufficient: trainer confirms error is due to access restriction, not a typo, missing group, expired token or network failure. Trainer confirms that group exists and you have no permission. Do not attempt to modify it. Portal: inspect IAM → View my access on your group; compare role and scope. If IAM read is restricted, trainer shows assigned role. Entra authentication identifies you; RBAC authorizes actions at a scope.

### 2. Enable managed identity (workstation)
```powershell
az vm identity assign -g $RG -n $TargetVM
if ($LASTEXITCODE -ne 0) { throw "Identity assignment failed" }
az vm identity show -g $RG -n $TargetVM --query '{principal:principalId,type:type}' -o table
```
This creates/uses the VM's identity in Entra. Expected: principal ID, SystemAssigned (possibly alongside user-assigned). It does not grant storage access. If policy restricts enablement, trainer uses preconfigured identity and records the limitation. Trainer grants Storage Blob Data Reader on dedicated container. Wait for permission propagation if necessary; no broad roles.

### 3. Verify data-plane access (target Windows VM only)
Use the trainer-supplied `$IdentityStorage` value (or dot-source `target-values.ps1` from your private package on the assigned target VM). Do not display or save the token.
```powershell
$token = (Invoke-RestMethod -Headers @{Metadata='true'} -Uri 'http://169.254.169.254/metadata/identity/oauth2/token?api-version=2018-02-01&resource=https%3A%2F%2Fstorage.azure.com%2F').access_token
try {
  $headers = @{Authorization="Bearer $token"; 'x-ms-version'='2021-12-02'; 'x-ms-date'=[DateTime]::UtcNow.ToString('R')}
  $response = Invoke-WebRequest -UseBasicParsing -Headers $headers -Uri "https://$IdentityStorage.blob.core.windows.net/identity-proof/proof.txt"
  $response.StatusCode
  $response.Content
} finally { Remove-Variable token,headers -ErrorAction SilentlyContinue }
```
IMDS supplies a token to the VM identity for Azure Storage. Bearer header authorizes the blob read; storage service version/date are request headers. Expected HTTP 200 and `identity-ok`. 403 can mean role or storage network restrictions; do not grant Owner. Trainer checks assigned scope, propagation and connectivity. This demonstrates actual data-plane access, not merely identity creation.

### Checkpoint
Show permitted read, negative test error and blob proof (never token). Retain identity and role until trainer cleanup.


---

<a id="lab-m04"></a>

## M04 — Modern and legacy application hosting (180 min total)

![Lab architecture](assets/release-map.png)


### Key concepts
App Service manages much of the hosting platform; IIS on a VM leaves OS and web-server responsibilities with the operator. A deployment artifact is a packaged release. Verify both health and business behavior before accepting a version; rollback restores a known-good artifact or site path.

Two 90-minute blocks. Required: deploy both apps, validate and roll back. No development exercise or deployment slots required. Use prepared artifacts. Workstation PowerShell for modern; target Windows VM for legacy.

### Part A — modern .NET API on App Service
**Before starting:** confirm both trainer-built artifacts exist and that their SHA256 values match the trainer manifest. Do not build during the required classroom lab. See [release readiness](reference/release-readiness.md).
### 1. Inspect the prepared web app
```powershell
./scripts/preflight.ps1
az webapp show -g $RG -n $App --query '{state:state,host:defaultHostName}' -o table
if ($LASTEXITCODE -ne 0) { throw 'Assigned App Service unavailable' }
$actualHost = az webapp show -g $RG -n $App --query defaultHostName -o tsv
if ($LASTEXITCODE -ne 0 -or "https://$actualHost" -ne $AppUrl) { throw 'Assigned hostname mismatch' }
az webapp config show -g $RG -n $App --query '{linuxRuntime:linuxFxVersion,windowsRuntime:netFrameworkVersion}'
```
App Service is managed hosting; trainer confirms runtime matches the supplied package. Confirm `$AppUrl` is the actual HTTPS endpoint. From the Day 1 folder, run `Set-Location ./modern-app/artifacts` to enter the folder containing both trainer-built ZIPs. Run `Get-ChildItem orderdesk-*.zip | Get-FileHash -Algorithm SHA256` and compare both hashes with the approved manifest before deploying. If either is missing or differs, HOLD. Do not rebuild or substitute artifacts without approval. Use [build instructions](modern-app/README.md) only if the trainer must rebuild.

### 2. Deploy known-good V1 and validate
```powershell
az webapp deploy -g $RG -n $App --src-path ./orderdesk-v1.zip --type zip
if ($LASTEXITCODE -ne 0) { throw "V1 deployment failed" }
./scripts/Test-OrderDeskRelease.ps1 -AppUrl $AppUrl -ExpectedRelease v1
# Only after PASS, inspect the actual response for evidence.
Invoke-RestMethod "$AppUrl/health"
Invoke-RestMethod "$AppUrl/api/orders"
```
`--src-path` selects published ZIP; `--type zip` deploys package. Wait for successful deployment and app startup. Expected health status `ok`, release `v1`, orders 101/102. The helper in each deployment block waits for bounded health/version/business validation. Its default is eight attempts, each HTTP request has an eight-second timeout and there is a five-second pause between attempts. An old release is not accepted while waiting. If readiness is not verified, stop and use trainer recovery. A failure stops release acceptance. Browser root shows OrderDesk. If wrong runtime or HTTP error, stop and ask trainer; inspect deployment logs, do not change random settings.

### 3. Release V2 and roll back
```powershell
az webapp deploy -g $RG -n $App --src-path ./orderdesk-v2.zip --type zip
if ($LASTEXITCODE -ne 0) { throw "V2 deployment failed" }
./scripts/Test-OrderDeskRelease.ps1 -AppUrl $AppUrl -ExpectedRelease v2
# Only after PASS, inspect the actual response for evidence.
Invoke-RestMethod "$AppUrl/health"
Invoke-RestMethod "$AppUrl/api/orders"
```
**STOP:** record the V2 helper PASS and actual response before proceeding. The helper is already in the command block; do not proceed after a failure.
```powershell
az webapp deploy -g $RG -n $App --src-path ./orderdesk-v1.zip --type zip
if ($LASTEXITCODE -ne 0) { throw "V1 deployment failed" }
./scripts/Test-OrderDeskRelease.ps1 -AppUrl $AppUrl -ExpectedRelease v1
# Only after PASS, inspect the actual response for evidence.
Invoke-RestMethod "$AppUrl/health"
Invoke-RestMethod "$AppUrl/api/orders"
```
Record the V1 helper PASS after rollback. Expected release v2, then v1; orders remain readable. The V2 business endpoint check must pass for normal exercise completion. If V2 fails, notify the trainer and recover V1 immediately; record V2 as failed, not passed. Do not continue until both version and business data are validated. Redeploy known-good artifact is the rollback mechanism for this lab. Record actual results after each deployment; do not proceed if version is wrong.

### Part B — legacy ASP.NET Framework 4.8 on IIS
Switch to the target VM now; do not execute IIS commands on your workstation. Trainer supplies two folders at C:\OrderDeskLab\v1 and v2 on target VM. Dedicated IIS site `OrderDeskLab`, port 80, .NET v4.0 app pool, ASP.NET 4.8 features ready. Run approved elevated Windows PowerShell on target VM only. Do not modify other IIS sites.

### 4. Inspect site and baseline
```powershell
Import-Module WebAdministration
Get-Website -Name OrderDeskLab | Select-Object Name,State,PhysicalPath,Bindings
foreach ($file in @('C:\OrderDeskLab\v1\Default.aspx','C:\OrderDeskLab\v1\Web.config','C:\OrderDeskLab\v2\Default.aspx','C:\OrderDeskLab\v2\Web.config')) {
    if (!(Test-Path $file -PathType Leaf)) { throw 'Missing approved IIS release files' }
}
$originalPath = (Get-Item 'IIS:\Sites\OrderDeskLab').physicalPath
```
IIS binding maps incoming requests; physicalPath selects content; application pool runs ASP.NET. Expected: site started, both files exist. Record original path for recovery. Trainer confirms ACLs and binding before changes.

### 5. Deploy V1, V2 and rollback V1
```powershell
Set-ItemProperty 'IIS:\Sites\OrderDeskLab' -Name physicalPath -Value 'C:\OrderDeskLab\v1'
(Invoke-WebRequest 'http://localhost/Default.aspx' -UseBasicParsing).Content
```
Expected HTML includes Release: v1 and server time. ASP.NET compiles on first request. Validate from probe using target DNS as well. Then:
```powershell
Set-ItemProperty 'IIS:\Sites\OrderDeskLab' -Name physicalPath -Value 'C:\OrderDeskLab\v2'
(Invoke-WebRequest 'http://localhost/Default.aspx' -UseBasicParsing).Content
```
On the probe, run `Invoke-WebRequest "http://$TargetDNS/Default.aspx" -UseBasicParsing` and verify the body contains `Release: v2`. On the target, if first-request compilation is still running, wait and retry only within the trainer recovery allowance; do not advance to rollback until the V2 page marker is verified. Only then restore V1 on IIS:
```powershell
Set-ItemProperty 'IIS:\Sites\OrderDeskLab' -Name physicalPath -Value 'C:\OrderDeskLab\v1'
(Invoke-WebRequest 'http://localhost/Default.aspx' -UseBasicParsing).Content
```
Expected v2 then v1. **Execute one release block at a time.** Validate the remote probe response after each release as well as localhost; the probe should show the same release. If site does not respond, check binding, app pool, folder ACL and ASP.NET feature with trainer. Recovery if required: `Set-ItemProperty 'IIS:\Sites\OrderDeskLab' -Name physicalPath -Value $originalPath` (only if recorded and approved).

### Completion evidence
Record HTTP/health result and release at each stage for both hosting models. Both must end on V1. Retain the environments for later training; no destructive cleanup by learners.


## Illustrative output and evidence
See [expected-output examples](reference/expected-outputs.md) and complete [learner evidence](reference/evidence.md) during the existing lab checkpoints. Examples are not actual Azure execution results.

## End-of-day handoff
Record six release results (modern and legacy V1/V2/V1), NSG allow/deny/recovery, DNS record, identity proof and cost evidence. Keep resources until trainer confirms Day 2 dependencies. Do not delete resource groups.

## Quick troubleshooting during the existing lab checkpoints

These are decision aids, not additional exercises. Record the first failure, corrective action and actual recovered result.

| Module | Symptom | First action | Recovery evidence |
|---|---|---|---|
| M01 | Wrong subscription / group | Compare both contexts and assigned resource IDs; stop before any write. | Assigned IDs and NSG resource ID. |
| M02 | DNS resolves but TCP fails | Inspect effective NSG rules and fresh connections; remove only the approved temporary deny. | DNS unchanged; TCP and HTTP recover. |
| M03 | Blob returns 403 | Trainer checks scoped data role, propagation and network; do not increase role scope. | HTTP 200 and identity-ok without token. |
| M04 | Release stays old or IIS shows wrong page | Verify artifact hash, startup, site path, binding and app pool; restore known-good V1. | Both hosting models end on V1 with remote evidence. |

## Command interpretation reference

Use during the existing demonstrations or when a command is unclear. Do not execute these abbreviated examples as separate commands; use the complete blocks above.

| Module | Command or control | Why it is used | Evidence / limitation |
|---|---|---|---|
| M01 | `az account show --query id -o tsv` | `--query` selects one field; `tsv` removes JSON quoting for comparison. | Exact assigned subscription ID; not proof of write rights. |
| M01 | `Update-AzTag -Operation Merge` | Adds or updates lab tag while retaining unrelated tags. | Read resource tags back; lab=day01. |
| M02 | `az network vnet subnet create --address-prefixes` | Adds reserved subnet range within assigned VNet. | qa-lab exists; no overlap with existing subnets. |
| M02 | `Resolve-DnsName` / `Test-NetConnection -Port 80` | First checks DNS; second checks TCP to port 80. | DNS remains correct even during intentional TCP denial. |
| M03 | `az vm identity assign` | Enables a VM identity; it does not assign data permissions. | Principal ID exists; trainer verifies scoped reader grant. |
| M03 | `Invoke-WebRequest` with bearer header | Uses VM token to request the assigned proof blob. | 200 and identity-ok; do not print headers or token. |
| M04 | `az webapp deploy --type zip` | Sends the approved publish archive to the assigned app. | Deployment success must be followed by exact release and data checks. |
| M04 | `Set-ItemProperty ... -Name physicalPath` | Changes the dedicated IIS site to the approved version folder. | Local and remote page show the expected release; final V1. |

Use the updated [learner evidence sheet](reference/evidence.md) during the existing checkpoints. Record original failures and recovered retests separately; fallback is not live completion.
