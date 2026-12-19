[Course Overview](../README.md) · [Day 1](../day-01/) · [Day 2](../day-02/) · [Day 3](../day-03/) · [Shared Tools](../shared/)

# Day 1 — Foundations and Application Deployment

**7 hours | 4 mandatory modules (`M01`–`M04`) | OrderDesk V1 & V2**

![Day 1 Overview](assets/START.png)

## Before We Begin

Today is all about getting comfortable in Azure and shipping our first application—**OrderDesk**, a small order-tracking web app.

By the end of the day, we will:
1. Connect to our Azure subscription safely from both Azure CLI and Azure PowerShell.
2. Build a private network, add DNS, and test how firewall rules (NSGs) block and allow traffic between two Azure Virtual Machines.
3. Give a virtual machine its own Azure identity so it can read a private file without any saved password.
4. Deploy **OrderDesk** (`v1`, then `v2`, then roll back to `v1`) to both **Azure App Service** and a **Windows IIS Virtual Machine**.

### How we work today
- **Your browser (Azure Portal + Cloud Shell) & VS Code:** Use **VS Code** on your laptop to view and edit files. If your laptop network blocks tool installs or direct Azure/web access, open **Azure Cloud Shell (PowerShell)** inside the Azure Portal (`>_` icon at the top)—it already has `az`, PowerShell 7, `Az` modules, `terraform`, `git`, and `python3` ready to use! (If your laptop allows local PowerShell 7, you can run from `day-01/` there as well.)
- **Work together in your group of 5:** Each group shares one isolated Azure resource group and one **IIS Target VM** (`grp01`–`grp04`). Take turns as the **driver** running write commands (`create`, `deploy`, `nsg rule`), while teammates follow along in the Azure Portal and Cloud Shell—never run two write commands at the same time in the same group.
- **Azure Virtual Machines (via Azure Bastion):** Your group's Windows VM has **no public IP address** and does **not** need RDP port `3389` from your laptop. Whenever a step says **Switch to IIS Target VM** (or **Probe VM**), connect over HTTPS (`443`) using **Azure Bastion** right in your browser:
  1. Open the [Azure Portal](https://portal.azure.com) and go to **Virtual machines**.
  2. Click your assigned VM (`probe` or `iis` target).
  3. In the left menu, click **Connect** → **Bastion** (or **Connect via Bastion**).
  4. Enter your lab username and password, then click **Connect**—a new browser tab opens your VM desktop.
- **Run one block at a time:** Copy and run one code block, wait for it to finish, and check that the output matches before moving on.
- **Keep your setup private:** Copy [scripts/learner-env.template.ps1](scripts/learner-env.template.ps1) to `scripts/learner-env.ps1` and fill in your assigned values. Never share tokens or passwords.

### Where each lab runs
Most of this 3-day course runs directly from **Azure Cloud Shell / your laptop and the Azure Portal**. We connect to Azure VMs via **Azure Bastion** for the steps that run inside the private VNet or on Windows IIS:
- **M02 (Steps 2 & 4):** **Probe VM** — to test Private DNS and NSG rules from inside the VNet.
- **M03 (Step 3):** **Your group's IIS Target VM** — to test the VM's Managed Identity (`169.254.169.254` IMDS).
- **M04 (Part B):** **Your group's IIS Target VM** — to host and roll back the legacy `.NET Framework 4.8` IIS site.
- **Days 2 & 3 (`M05`–`M12`):** Focus on PaaS services (Storage, SQL, Key Vault, App Service, Terraform, Jenkins, and Application Insights) from Cloud Shell and the Azure Portal.

![Azure Bastion and Shared VNet Architecture](assets/bastion-architecture.png)

## Day 1 Checkpoints

| Module | Where you work | What to verify | Reference |
|---|---|---|---|
| **M01** | Your laptop + Azure Portal | Active subscription/tenant, NSG created, `lab=day01` tag, cost view | [M01](#lab-m01) |
| **M02** | Your laptop → **Probe VM (Bastion)** | Private DNS resolves, TCP 80 & HTTP 200 pass, NSG deny blocks TCP, then recovers | [M02](#lab-m02) |
| **M03** | Your laptop → **IIS Target VM (Bastion)** | Permitted vs denied resource group, VM identity enabled, Blob read returns `identity-ok` | [M03](#lab-m03) |
| **M04** | Your laptop + **IIS Target VM (Bastion)** | App Service & IIS both deploy `v1` → `v2` → roll back to `v1` | [M04](#lab-m04) |

---

<a id="lab-m01"></a>

## M01 — Azure Fundamentals (60 min)

![M01 Azure Fundamentals](assets/M01.png)

Before we touch any servers or networks, we need to make sure we are working in the right Azure account and folder—just like checking you are logged into the right environment before making a change at work.

In Azure, your **Tenant** is the company directory, your **Subscription** is the billing boundary, and a **Resource Group** is the folder that holds related resources. Whether you click in the **Azure Portal**, run **Azure CLI (`az`)**, or use **Azure PowerShell (`Az`)**, all three talk to the exact same Azure Resource Manager behind the scenes.

### 1. Sign in and check your Azure context

> **Where you run this:** Your laptop (PowerShell 7, inside the `day-01/` folder)

First, load your assigned lab variables from `scripts/learner-env.ps1`, sign in to Azure CLI, and make sure your active subscription and tenant match what you were given.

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
az account show --query '{name:name,subscription:id,tenant:tenantId}' -o table
if ($LASTEXITCODE -ne 0) { throw "Account lookup failed" }
$activeSub = az account show --query id -o tsv
if ($LASTEXITCODE -ne 0 -or $activeSub -ne $Subscription) { throw "Subscription mismatch" }
$activeTenant = az account show --query tenantId -o tsv
if ($LASTEXITCODE -ne 0 -or $activeTenant -ne $Tenant) { throw "Tenant mismatch" }
```

Sample output from a live check:
```text
Name    Subscription                          Tenant
------  ------------------------------------  ------------------------------------
MSDN    cab7799e-bdd5-4b31-a003-c56612e38f3e  2a259c7d-f11a-4d74-846e-900f4c90805a
```

Azure PowerShell keeps its own separate login from Azure CLI, so let's sign in there too and run our preflight check to confirm both tools point to the same subscription and web app.

```powershell
Connect-AzAccount -Tenant $Tenant -ErrorAction Stop
Set-AzContext -Subscription $Subscription -ErrorAction Stop
./scripts/preflight.ps1
```

If `preflight.ps1` reports any mismatch, stop and fix your context before creating anything.

### 2. Inspect your resource group and create an NSG

> **Where you run this:** Azure Portal, then your laptop (PowerShell 7)

Open the **Azure Portal**, go to **Resource groups**, and click your assigned group (`$RG`). Look at its region, tags, and the resources already inside it.

Now let's create a **Network Security Group (NSG)** from Azure CLI—we will use this same NSG in Module 2 to control network traffic.

```powershell
az group show -n $ScratchRG --query id -o tsv
if ($LASTEXITCODE -ne 0) { throw "Scratch group unavailable" }
$existingNsg = az network nsg list -g $RG --query "[?name=='$Nsg'].name" -o tsv
if ($LASTEXITCODE -ne 0 -or $existingNsg) { throw 'NSG name already exists; ask trainer before continuing' }
az network nsg create -g $RG -n $Nsg -l $Region --tags purpose=training
if ($LASTEXITCODE -ne 0) { throw "NSG creation failed" }
az network nsg show -g $RG -n $Nsg --query id -o tsv
if ($LASTEXITCODE -ne 0) { throw "NSG verification failed" }
```

### 3. View the same resources with Azure PowerShell

> **Where you run this:** Your laptop (PowerShell 7)

Let's list the resource group and the NSG we just created using `Az` PowerShell, and notice how it shows the exact same resources you saw in the Portal and CLI.

```powershell
./scripts/preflight.ps1
Get-AzResourceGroup -Name $RG
Get-AzResource -ResourceGroupName $RG | Select-Object Name, ResourceType
```

### 4. Add a tag without overwriting existing tags

> **Where you run this:** Your laptop (PowerShell 7)

Tags help teams track owners, environments, and costs (tags never grant permissions). Using `-Operation Merge` adds our new `lab=day01` tag while keeping `purpose=training` intact.

```powershell
./scripts/preflight.ps1
$resource = Get-AzResource -ResourceGroupName $RG -Name $Nsg -ResourceType Microsoft.Network/networkSecurityGroups -ErrorAction Stop
if (-not $resource.ResourceId) { throw "NSG not found" }
Update-AzTag -ResourceId $resource.ResourceId -Tag @{lab='day01'} -Operation Merge -ErrorAction Stop
(Get-AzResource -ResourceId $resource.ResourceId).Tags
```

Refresh the **Tags** blade on your NSG in the Azure Portal—you should see both `purpose=training` and `lab=day01`.

### 5. Check cost visibility

In the Azure Portal, open **Cost Management** on your resource group (if your role allows) or review the trainer's cost sheet. Notice the difference between:
- **Fixed / hourly resources** (like App Service Plans, Azure Bastion, and running VMs) that bill even when idle.
- **Usage-based resources** (like Storage transactions or outbound data).

Keep all resources created in M01—we need the NSG in M02.

---

<a id="lab-m02"></a>

## M02 — Azure Networking (90 min)

![M02 Azure Networking](assets/M02.png)
![Network Architecture](assets/network-map.png)

Now that our account and NSG are ready, let's look at how machines talk to each other inside Azure.

A **Virtual Network (VNet)** is your private network in the cloud, split into smaller **subnets**. An **NSG** acts like a traffic guard checking source IP, destination IP, port, and priority (lower priority numbers win first). And **Private DNS** turns friendly names like `orderdesk.yourzone.training.internal` into private IP addresses—though remember, DNS finding an IP does *not* guarantee the web port is open!

### 1. Create a practice VNet and add a QA subnet

> **Where you run this:** Your laptop (PowerShell 7)

First, we create a small standalone practice VNet (`$PracticeVNet`) so you can see how CIDR address spaces and subnets work without disturbing our running lab VMs.

```powershell
./scripts/preflight.ps1
$practiceMatches = az network vnet list -g $RG --query "[?name=='$PracticeVNet'].name" -o tsv
if ($LASTEXITCODE -ne 0 -or $practiceMatches) { throw 'Practice VNet name already exists; check with trainer' }
az network vnet create -g $RG -n $PracticeVNet -l $Region --address-prefixes $PracticeCIDR --subnet-name practice --subnet-prefixes $PracticeSubnetCIDR
if ($LASTEXITCODE -ne 0) { throw "Network operation failed" }
az network vnet show -g $RG -n $PracticeVNet --query '{name:name,prefixes:addressSpace.addressPrefixes,subnets:subnets[].name}' -o json
```

Next, inspect our main working VNet (`$VNet`) and add a new `qa-lab` subnet using a non-overlapping IP range (`$NewSubnetCIDR`).

```powershell
az network vnet show -g $RG -n $VNet --query addressSpace.addressPrefixes -o tsv
if ($LASTEXITCODE -ne 0) { throw 'Assigned working VNet unavailable' }
az network vnet subnet list -g $RG --vnet-name $VNet -o table
if ($LASTEXITCODE -ne 0) { throw 'Cannot inspect assigned subnets' }
$existingQaSubnet = az network vnet subnet list -g $RG --vnet-name $VNet --query "[?name=='qa-lab'].name" -o tsv
if ($LASTEXITCODE -ne 0 -or $existingQaSubnet) { throw 'qa-lab already exists; stop before modifying' }
az network vnet subnet create -g $RG --vnet-name $VNet -n qa-lab --address-prefixes $NewSubnetCIDR
if ($LASTEXITCODE -ne 0) { throw "Subnet creation failed" }
```

### 2. Point Private DNS to the target VM and test from the Probe VM

> **Where you run this:** Your laptop (PowerShell 7), then **Azure VM (Probe VM via Azure Bastion)**

Let's add an `A` record named `orderdesk` inside our Private DNS zone pointing to the IIS Target VM's private IP (`$TargetIP`).

```powershell
$existingDnsRecord = az network private-dns record-set a list -g $RG -z $DnsZone --query "[?name=='orderdesk'].name" -o tsv
if ($LASTEXITCODE -ne 0 -or $existingDnsRecord) { throw 'OrderDesk DNS record already exists; check with trainer' }
az network private-dns record-set a add-record -g $RG -z $DnsZone -n orderdesk -a $TargetIP
if ($LASTEXITCODE -ne 0) { throw "DNS creation failed" }
az network private-dns record-set a show -g $RG -z $DnsZone -n orderdesk --query aRecords -o table
```

> **Switch to Azure VM — Probe VM (via Azure Bastion):**
> Open **Azure Portal → Virtual machines → your Probe VM → Connect → Bastion** and sign in. Open PowerShell on the Probe VM and run the checks below (never copy your Azure CLI login to the Probe VM).

Let's verify three separate layers from the Probe VM: name resolution (`Resolve-DnsName`), TCP port 80 (`Test-NetConnection`), and HTTP response (`Invoke-WebRequest`).

```powershell
Resolve-DnsName $TargetDNS
Test-NetConnection $TargetIP -Port 80
Invoke-WebRequest "http://$TargetDNS/" -UseBasicParsing | Select-Object StatusCode
```

You should see the private IP address, `TcpTestSucceeded : True`, and `StatusCode : 200`.

### 3. Attach the NSG and allow traffic from the Probe subnet

> **Where you run this:** Your laptop (PowerShell 7)

Back on your laptop, check if the target subnet already has an NSG attached. Then add an explicit `Allow` rule (priority `200`) for TCP port `80` from `$ProbeCIDR` to `$TargetIP`, and attach `$Nsg` to `$TargetSubnet`.

```powershell
./scripts/preflight.ps1
$OriginalNsgId = az network vnet subnet show -g $RG --vnet-name $VNet -n $TargetSubnet --query networkSecurityGroup.id -o tsv
if ($LASTEXITCODE -ne 0) { throw "Cannot inspect subnet association" }
$OriginalNsgId
$ExpectedNsgId = "/subscriptions/$Subscription/resourceGroups/$RG/providers/Microsoft.Network/networkSecurityGroups/$Nsg"
if ($OriginalNsgId -and $OriginalNsgId -ne $ExpectedNsgId) { throw "Unexpected existing NSG; stop" }

$namedRules = az network nsg rule list -g $RG --nsg-name $Nsg --query "[?name=='allow-probe-http' || name=='deny-probe-http'].name" -o tsv
if ($LASTEXITCODE -ne 0 -or $namedRules) { throw 'Training rules already exist; check with trainer' }
az network nsg rule create -g $RG --nsg-name $Nsg -n allow-probe-http --priority 200 --source-address-prefixes $ProbeCIDR --destination-address-prefixes $TargetIP --destination-port-ranges 80 --source-port-ranges '*' --protocol Tcp --access Allow --direction Inbound
if ($LASTEXITCODE -ne 0) { throw "NSG rule creation failed" }
az network vnet subnet update -g $RG --vnet-name $VNet -n $TargetSubnet --network-security-group $Nsg
if ($LASTEXITCODE -ne 0) { throw "Network operation failed" }
```

### 4. Test an intentional block and recover

> **Where you run this:** Your laptop (PowerShell 7), then **Azure VM (Probe VM via Azure Bastion)**

Because Azure VNets allow internal traffic by default, we add a higher-priority `Deny` rule (`priority 100`, which beats `200`) to simulate a misconfigured firewall.

```powershell
az network nsg rule create -g $RG --nsg-name $Nsg -n deny-probe-http --priority 100 --source-address-prefixes $ProbeCIDR --destination-address-prefixes $TargetIP --destination-port-ranges 80 --source-port-ranges '*' --protocol Tcp --access Deny --direction Inbound
if ($LASTEXITCODE -ne 0) { throw "NSG rule creation failed" }
az network nsg rule list -g $RG --nsg-name $Nsg -o table
```

> **Switch to Azure VM — Probe VM (via Azure Bastion):**
> Run `Resolve-DnsName $TargetDNS` and `Test-NetConnection $TargetIP -Port 80`. Notice that **DNS still resolves**, but **TCP port 80 now fails** (`TcpTestSucceeded : False`). That proves DNS and firewall rules are completely separate layers!

Now return to your laptop, verify we are deleting only our temporary `deny-probe-http` rule, and remove it to restore traffic.

```powershell
./scripts/preflight.ps1
$denyRule = az network nsg rule show -g $RG --nsg-name $Nsg -n deny-probe-http -o json | ConvertFrom-Json
if ($LASTEXITCODE -ne 0 -or !$denyRule) { throw 'Cannot inspect temporary deny rule' }
function Test-LabRuleValue($single,$multiple,[string]$expected) {
    $values = @(@($single) + @($multiple) | Where-Object { $_ -ne $null -and "$_" -ne '' } | Select-Object -Unique)
    return ($values.Count -eq 1 -and "$($values[0])" -eq $expected)
}
if ($denyRule.priority -ne 100 -or $denyRule.access -ne 'Deny' -or $denyRule.direction -ne 'Inbound' -or $denyRule.protocol -ne 'Tcp' -or !(Test-LabRuleValue $denyRule.sourceAddressPrefix $denyRule.sourceAddressPrefixes $ProbeCIDR) -or !(Test-LabRuleValue $denyRule.destinationAddressPrefix $denyRule.destinationAddressPrefixes $TargetIP) -or !(Test-LabRuleValue $denyRule.destinationPortRange $denyRule.destinationPortRanges '80') -or !(Test-LabRuleValue $denyRule.sourcePortRange $denyRule.sourcePortRanges '*')) { throw 'Rule does not match expected experiment' }
az network nsg rule delete -g $RG --nsg-name $Nsg -n deny-probe-http
if ($LASTEXITCODE -ne 0) { throw "Network operation failed" }
```

Switch back to the **Probe VM (Bastion)** and run `Test-NetConnection $TargetIP -Port 80` and `Invoke-WebRequest "http://$TargetDNS/" -UseBasicParsing`—both should pass again (`True` and `200`).

---

<a id="lab-m03"></a>

## M03 — Identity and Access (90 min)

![M03 Identity and Access](assets/M03.png)
![Identity Architecture](assets/identity-map.png)

With our network working, let's solve a common security problem: how does an application running on a VM read a private file in Azure Storage **without storing any password or access key in its config files**?

The answer is **Managed Identity**. First, we will check what our own user account is allowed (and blocked) from reading using **RBAC (Role-Based Access Control)**. Then we will turn on a Managed Identity for the IIS Target VM and use it to read a private blob.

### 1. Check allowed vs denied access

> **Where you run this:** Your laptop (PowerShell 7)

The first command shows who you are signed in as. The second reads your assigned resource group (should succeed). The third tries to read a separate isolated group `$DeniedRG` (should fail with an authorization error, proving RBAC isolates teams).

```powershell
./scripts/preflight.ps1
az account show --query '{user:user.name,tenant:tenantId}' -o table
az group show -n $RG --query id -o tsv
if ($LASTEXITCODE -ne 0) { throw 'Assigned group read failed; stop' }
az group show -n $DeniedRG --query id -o tsv
$deniedExit = $LASTEXITCODE
if ($deniedExit -eq 0) { throw 'HOLD: denied group unexpectedly readable; trainer must review role scope' }
```

In the Azure Portal, open your resource group `$RG` → **Access control (IAM)** → **View my access** to see your role and scope.

### 2. Turn on Managed Identity on the IIS Target VM

> **Where you run this:** Your laptop (PowerShell 7)

Now let's give our Windows IIS VM (`$TargetVM`) its own Entra ID identity. Notice that creating the identity only registers the VM in Entra—it does **not** grant access to Storage yet (your trainer grants `Storage Blob Data Reader` on the proof container).

```powershell
az vm identity assign -g $RG -n $TargetVM
if ($LASTEXITCODE -ne 0) { throw "Identity assignment failed" }
az vm identity show -g $RG -n $TargetVM --query '{principal:principalId,type:type}' -o table
```

> **Note:** Azure Windows VM computer names have a **15-character limit**, so target VM names are kept short (for example, `azlab1219-iis`).

### 3. Read a private Blob using the VM's identity

> **Where you run this:** **Azure VM — IIS Target VM (via Azure Bastion)**

Open **Azure Portal → Virtual machines → your IIS Target VM → Connect → Bastion** and open PowerShell on the VM.

Inside the VM, we ask Azure's local metadata service (`169.254.169.254`, also called IMDS) for a short-lived token for Azure Storage, then use that token to download `proof.txt`. Never print or save the token itself.

```powershell
$token = (Invoke-RestMethod -Headers @{Metadata='true'} -Uri 'http://169.254.169.254/metadata/identity/oauth2/token?api-version=2018-02-01&resource=https%3A%2F%2Fstorage.azure.com%2F').access_token
try {
  $headers = @{Authorization="Bearer $token"; 'x-ms-version'='2021-12-02'; 'x-ms-date'=[DateTime]::UtcNow.ToString('R')}
  $response = Invoke-WebRequest -UseBasicParsing -Headers $headers -Uri "https://$IdentityStorage.blob.core.windows.net/identity-proof/proof.txt"
  $response.StatusCode
  $response.Content
} finally { Remove-Variable token,headers -ErrorAction SilentlyContinue }
```

You should see `200` and `identity-ok`. If you get `403`, wait a minute for RBAC propagation or ask your trainer to check the role scope.

---

<a id="lab-m04"></a>

## M04 — Modern and Legacy Application Hosting (180 min)

![M04 Application Hosting](assets/M04.png)
![Release Architecture](assets/release-map.png)

Now we are ready to ship **OrderDesk**! In real companies, teams often maintain both **modern .NET** apps (hosted on **Azure App Service** where Azure manages the OS) and **older .NET Framework 4.8** apps (hosted on **Windows Server + IIS** where you manage the server).

Today we will deploy **both**—starting with `v1`, upgrading to `v2`, and practicing a safe **rollback to `v1`** on each platform.

### Part A — Modern .NET 10 API on Azure App Service

> **Where you run this:** Your laptop (PowerShell 7)

First, confirm the App Service is running `DOTNETCORE:10.0` and check the SHA256 hashes of the pre-built release ZIPs (`orderdesk-v1.zip` and `orderdesk-v2.zip`).

```powershell
./scripts/preflight.ps1
az webapp show -g $RG -n $App --query '{state:state,host:defaultHostName}' -o table
if ($LASTEXITCODE -ne 0) { throw 'Assigned App Service unavailable' }
$actualHost = az webapp show -g $RG -n $App --query defaultHostName -o tsv
if ($LASTEXITCODE -ne 0 -or "https://$actualHost" -ne $AppUrl) { throw 'Assigned hostname mismatch' }
az webapp config show -g $RG -n $App --query '{linuxRuntime:linuxFxVersion,windowsRuntime:netFrameworkVersion}'
```

#### Deploy V1 and verify
```powershell
az webapp deploy -g $RG -n $App --src-path ./orderdesk-v1.zip --type zip
if ($LASTEXITCODE -ne 0) { throw "V1 deployment failed" }
./scripts/Test-OrderDeskRelease.ps1 -AppUrl $AppUrl -ExpectedRelease v1
Invoke-RestMethod "$AppUrl/health"
Invoke-RestMethod "$AppUrl/api/orders"
```

> **Live Azure Tip:** On Linux App Service (`B1`), the container takes roughly **50–80 seconds** to restart after `az webapp deploy`. Always let `Test-OrderDeskRelease.ps1` poll `/health` until the expected release appears—checking too early (e.g., after 5 seconds) can still hit the previous container instance!

Sample live output:
```text
status release
------ -------
ok     v1

id status
-- ------
101 Ready
102 Pending
```

#### Upgrade to V2, then roll back to V1
```powershell
az webapp deploy -g $RG -n $App --src-path ./orderdesk-v2.zip --type zip
if ($LASTEXITCODE -ne 0) { throw "V2 deployment failed" }
./scripts/Test-OrderDeskRelease.ps1 -AppUrl $AppUrl -ExpectedRelease v2
Invoke-RestMethod "$AppUrl/health"
Invoke-RestMethod "$AppUrl/api/orders"
```

Once `v2` is confirmed, practice rolling back by redeploying the known-good `v1` package:

```powershell
az webapp deploy -g $RG -n $App --src-path ./orderdesk-v1.zip --type zip
if ($LASTEXITCODE -ne 0) { throw "V1 rollback failed" }
./scripts/Test-OrderDeskRelease.ps1 -AppUrl $AppUrl -ExpectedRelease v1
Invoke-RestMethod "$AppUrl/health"
Invoke-RestMethod "$AppUrl/api/orders"
```

### Part B — Legacy ASP.NET Framework 4.8 on Windows IIS

> **Where you run this:** **Azure VM — IIS Target VM (via Azure Bastion)**, then verify from **Probe VM (via Azure Bastion)**

Open **Azure Portal → Virtual machines → your IIS Target VM → Connect → Bastion** and start an **elevated Windows PowerShell** window. (Do not run IIS commands on your laptop.)

Inspect the prepared `OrderDeskLab` site and verify both `v1` and `v2` folders exist under `C:\OrderDeskLab\`:

```powershell
Import-Module WebAdministration
Get-Website -Name OrderDeskLab | Select-Object Name,State,PhysicalPath,Bindings
foreach ($file in @('C:\OrderDeskLab\v1\Default.aspx','C:\OrderDeskLab\v1\Web.config','C:\OrderDeskLab\v2\Default.aspx','C:\OrderDeskLab\v2\Web.config')) {
    if (!(Test-Path $file -PathType Leaf)) { throw 'Missing approved IIS release files' }
}
$originalPath = (Get-Item 'IIS:\Sites\OrderDeskLab').physicalPath
```

Switch IIS to `v1` and check it locally:
```powershell
Set-ItemProperty 'IIS:\Sites\OrderDeskLab' -Name physicalPath -Value 'C:\OrderDeskLab\v1'
(Invoke-WebRequest 'http://localhost/Default.aspx' -UseBasicParsing).Content
```

Now switch IIS to `v2`, check locally, and also verify from your **Probe VM (Bastion)** using `Invoke-WebRequest "http://$TargetDNS/Default.aspx" -UseBasicParsing`:
```powershell
Set-ItemProperty 'IIS:\Sites\OrderDeskLab' -Name physicalPath -Value 'C:\OrderDeskLab\v2'
(Invoke-WebRequest 'http://localhost/Default.aspx' -UseBasicParsing).Content
```

Finally, roll IIS back to `v1` and verify both locally and from the Probe VM:
```powershell
Set-ItemProperty 'IIS:\Sites\OrderDeskLab' -Name physicalPath -Value 'C:\OrderDeskLab\v1'
(Invoke-WebRequest 'http://localhost/Default.aspx' -UseBasicParsing).Content
```

---

![Day 1 Wrap Up](assets/WRAP.png)

## End-of-Day Handoff

Before wrapping up Day 1:
- Confirm both **App Service** and **IIS** are back on **`v1`**.
- Keep all resource groups, NSGs, and the App Service intact—Day 2 builds directly on top of today's App Service!
- Record your results in [reference/evidence.md](reference/evidence.md) (see [reference/expected-outputs.md](reference/expected-outputs.md) and [reference/quick-reference.md](reference/quick-reference.md) if you need help).

## Quick Troubleshooting

| Module | What went wrong | First thing to check |
|---|---|---|
| **M01** | Wrong subscription or group | Run `./scripts/preflight.ps1` and check both `az account show` and `Get-AzContext`. |
| **M02** | DNS resolves, but TCP 80 fails | Check NSG rules on `$TargetSubnet` and remove only `deny-probe-http` if still present. |
| **M03** | Blob read returns `403` | Wait 1–2 minutes for RBAC propagation, or ask your trainer to check `Storage Blob Data Reader` scope. |
| **M04** | App Service still shows old version | Linux containers take ~50–80s to restart; re-run `./scripts/Test-OrderDeskRelease.ps1`. |
