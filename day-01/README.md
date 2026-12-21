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
- **Your browser (Incognito / InPrivate Azure Portal + Cloud Shell) & VS Code:** Always open the [Azure Portal](https://portal.azure.com) in a **new Incognito / InPrivate window** (`Ctrl+Shift+N`) so your training `@attt21.onmicrosoft.com` login does not clash with any personal or company Microsoft account. Use **VS Code** on your laptop to view and edit files. If your laptop network blocks tool installs or direct Azure/web access, open **Azure Cloud Shell (PowerShell)** inside the Azure Portal (`>_` icon at the top)—it already has `az`, PowerShell 7, `Az` modules, `terraform`, `git`, and `python3` ready to use! (If your laptop allows local PowerShell 7, you can run from `day-01/` there as well.)
- **Work together in your group of 5:** Each group shares one isolated Azure resource group (`grp01-rg`–`grp04-rg`) and one **IIS Target VM** (`grp01-iis`–`grp04-iis`). Take turns acting as the **Active Lead**—the one teammate running shared write commands (`create`, `deploy`, `nsg rule`) for that module so teammates do not overwrite each other—while the other 4 teammates follow along, verify in the Azure Portal, and run read-only tests.
- **Azure Virtual Machines (via Azure Bastion):** Every student also has a **dedicated Windows VM (`user01-vm`–`user20-vm`)** (in `eastus2` for Groups 1–2 and `westus2` for Groups 3–4), alongside each group's `grp0X-iis` VM and `shared-probe`. All VMs have **no public IP address** and do **not** need RDP port `3389` from your laptop. Whenever a step says **Switch to your VM / IIS Target VM / Client Test VM**, connect over HTTPS (`443`) using **Azure Bastion** right in your browser:
  1. In your **Incognito / InPrivate browser window** signed into the [Azure Portal](https://portal.azure.com), go to **Virtual machines**.
  2. Click your assigned VM (`probe` or `iis` target).
  3. In the left menu, click **Connect** → **Bastion** (or **Connect via Bastion**).
  4. Enter your lab username and password, then click **Connect**—a new browser tab opens your VM desktop.
  5. **Copy/Paste inside Bastion:** Click the **`>>`** chevron on the left edge of the Bastion browser tab to open its **Clipboard** box before pasting PowerShell commands into the VM.
- **Run one block at a time:** Copy and run one code block, wait for it to finish, and check that the output matches before moving on.
- **Keep your setup private (First-time Cloud Shell setup):**
  1. In the Azure Portal top bar, click the **Cloud Shell (`>_`)** icon **(1)**, click **Switch to PowerShell** **(2)** if Bash opens, and use the terminal prompt **(3)**.

![Azure Portal Cloud Shell Open](assets/portal-cloudshell-open.png)

> **Screenshot guide:** **1** Click **Cloud Shell (`>_`)** · **2** Switch to **PowerShell** · **3** Run `git clone` and setup commands at the prompt.

  2. Clone the course repository once inside Cloud Shell:
     ```powershell
     git clone https://github.com/atingupta2005/azure-practical-training-3days-noida-2026.git
     cd azure-practical-training-3days-noida-2026/day-01
     ```
  3. Load your group's pre-filled non-secret config directly from [../shared/env/](../shared/env/) (example for **Group 1**), or copy `scripts/learner-env.template.ps1` to `scripts/learner-env.ps1`:
     ```powershell
     # Replace grp01 with grp01..grp04 for your group, and set $Nsg to your personal NSG name:
     . ../shared/env/learner-day01.grp01.ps1
     $Nsg = "$RG-user01-nsg"   # e.g., grp01-user01-nsg (use your own userXX)
     ```
     Never share tokens or passwords. For the complete day-by-day VM, terminal, and tool table, see [../shared/lab-matrix.md](../shared/lab-matrix.md).

### Where each lab runs
Most of this 3-day course runs directly from **Azure Cloud Shell / your laptop and the Azure Portal**. We connect to Azure VMs via **Azure Bastion** for the steps that run inside the private VNet or on Windows IIS:
- **M02 (Steps 2 & 4):** **Client Test VM (`shared-probe`)** — a client/tester VM used to test Private DNS and NSG rules from inside the VNet.
- **M03 (Step 3):** **Your group's IIS Target VM** — to test the VM's Managed Identity (`169.254.169.254` IMDS).
- **M04 (Part B):** **Your group's IIS Target VM** — to host and roll back the legacy `.NET Framework 4.8` IIS site.
- **Days 2 & 3 (`M05`–`M12`):** Focus on PaaS services (Storage, SQL, Key Vault, App Service, Terraform, Jenkins, and Application Insights) from Cloud Shell and the Azure Portal.

![Azure Bastion and Shared VNet Architecture](assets/bastion-architecture.png)
![Azure Portal Connect via Bastion](assets/portal-bastion-grp01-iis.png)

> **Screenshot guide:** **1** Open **Connect → Bastion** in the left menu · **2** Keep **VM Password** selected · **3–4** Enter your VM username and password · **5** Click **Connect** to open the VM in a new browser tab.

## Day 1 Checkpoints & Group Roles

Number yourselves **Member 1–5** in your group (`user01`–`user05` in Group 1, `user06`–`user10` in Group 2, etc.) so everyone stays hands-on:

| Module | Active Lead (runs shared writes) | What the other 4 teammates do | What to verify | Reference |
|---|---|---|---|---|
| **M01** | **Everyone** (individual) | Create your own `grp0X-<user>-nsg` & tags | Active subscription/tenant, NSG created, `lab=day01` tag | [M01](#lab-m01) |
| **M02** | **Member 1** (shared DNS/NSG) + **Everyone** (`grp0X-<user>-vnet`) | Create own Practice VNet; verify DNS & NSG rules in Portal and Client Test VM | Private DNS resolves, allow rule + NIC attach succeed, TCP 80 & HTTP 200 pass, NSG deny blocks TCP, then recovers | [M02](#lab-m02) |
| **M03** | **Member 2** (VM identity + IMDS) | Everyone checks Portal IAM (`Reader` vs `Contributor`) on `$RG` and `$DeniedRG` | Write denied on `$DeniedRG`, VM identity enabled, Blob read returns `identity-ok` | [M03](#lab-m03) |
| **M04** | **Member 3** (App Service & IIS deploy) | Test `$AppUrl/health`, `$AppUrl/api/orders`, and IIS pages in browser | App Service & IIS both deploy `v1` → `v2` → roll back to `v1` | [M04](#lab-m04) |

---

<a id="lab-m01"></a>

## M01 — Azure Fundamentals (60 min)

![M01 Azure Fundamentals](assets/M01.png)

> **What each student does in M01:**
> - **All 5 Members (Individual):** Sign in to Azure Portal with your own `userXX@attt21.onmicrosoft.com` account, inspect your group's `grp0X-rg`, create your own NSG (`grp0X-<user>-nsg`), and add the `lab=day01` tag.
> - **Optional:** Run the Cloud Shell / PowerShell check to compare Portal vs. CLI.

Before we touch any servers or networks, we need to make sure we are working in the right Azure account and folder—just like checking you are logged into the right environment before making a change at work.

In Azure, your **Tenant** is the company directory, your **Subscription** is the billing boundary, and a **Resource Group** is the folder that holds related resources. Whether you click in the **Azure Portal**, run **Azure CLI (`az`)**, or use **Azure PowerShell (`Az`)**, all three talk to the exact same Azure Resource Manager behind the scenes.

### 1. Sign in and check your Azure context

> **Where you run this:** Azure Portal (web browser)  
> **Who does this:** **All 5 members** (each signs in with their own `userXX@attt21.onmicrosoft.com` account)

1. Open a **new Incognito / InPrivate browser window** (`Ctrl+Shift+N` in Chrome or Edge), go to the [Azure Portal](https://portal.azure.com), and sign in with your assigned `userXX@attt21.onmicrosoft.com` account. *(Using Incognito prevents your personal or work Microsoft session from interfering with the training tenant.)*
2. Click the **Settings (gear)** icon **(1)** in the top bar → **Directories + subscriptions** **(2)** and confirm your active **Current directory** (`attt21.onmicrosoft.com`) **(3)** and **Subscription** (`MSDN`) match your group worksheet.

![Azure Portal Directories and Subscriptions](assets/portal-directories-subscriptions.png)

> **Screenshot guide:** **1** Click the **Settings (gear)** icon in the top bar · **2** Open **Directories + subscriptions** · **3** Confirm **Current directory** shows `attt21.onmicrosoft.com`.

<details>
<summary>Optional: Check context from Azure Cloud Shell / PowerShell 7</summary>

*(In Azure Cloud Shell you are already signed in; on your dedicated VM or Guacamole terminal, run `az login --use-device-code` first. Then load your group's pre-filled config from `../shared/env/`.)*

```powershell
# Replace grp01 with grp01..grp04 for your group:
. ../shared/env/learner-day01.grp01.ps1
az account set --subscription $Subscription
az account show --query '{name:name,subscription:id,tenant:tenantId}' -o table
```

Expected output:
```text
Name    Subscription                          Tenant
------  ------------------------------------  ------------------------------------
MSDN    <your-subscription-id>                <your-tenant-id>
```

</details>

### 2. Inspect your resource group and create an NSG

> **Where you run this:** Azure Portal  
> **Who does this:** **All 5 members** (each creates their own `grp0X-<user>-nsg` inside `$RG`)

- **What is a Resource Group (RG)?** Think of an RG (`grp01-rg`) as a **logical project folder** in Azure that groups related VMs, networks, storage, and permissions so you can manage access (`RBAC`) and lifecycle in one place.
- **What is an NSG (Network Security Group)?** Think of an NSG as a **cloud firewall rulebook** (Allow/Deny rules checked by Priority from lowest number up) that later controls which IP addresses and ports (such as HTTP `80`) can reach a subnet or VM NIC.

1. In the **Azure Portal**, search for **Resource groups** in the top search bar and open your group's resource group (`$RG`, e.g., `grp01-rg`). Check its **Location** (`centralindia`) and existing resources on the **Overview** page.

![Azure Portal Resource Group Overview](assets/portal-rg-grp01.png)

> **Screenshot guide:** **1** Open your group's resource group (`grp01-rg`) · **2** Click **Access control (IAM)** · **3** Click **Tags** · **4** Click **+ Create** to add a new resource.

   - Inside **Overview**, review the existing resources (`grp01-iis`, `grp01nd26st`, `grp01-law`, etc.) **(2)** and note the **+ Create** button **(1)**:

![Azure Portal Resource Group Resources](assets/portal-rg-resources.png)

> **Screenshot guide:** **1** **+ Create** adds a new resource inside `grp01-rg` · **2** Existing resources in `grp01-rg` (`grp01-iis`, `grp01nd26st`, `grp01-law`).

   - Click **Access control (IAM)** **(1)** to inspect your group permissions (**View my access** **(2)** and **Role assignments** **(3)**):

![Azure Portal Resource Group Access Control IAM](assets/portal-rg-iam-blade.png)

> **Screenshot guide:** **1** Open **Access control (IAM)** · **2** Click **View my access** to see your `Contributor` role · **3** Switch to **Role assignments** to view group members.

   - Click **Tags** **(1)** to see the group's existing tags (`purpose: training`) **(2)**:

![Azure Portal Resource Group Tags](assets/portal-rg-tags-blade.png)

> **Screenshot guide:** **1** Open **Tags** in the left menu · **2** Confirm existing tags (`purpose: training`).

   - Clicking **+ Create** from **Overview** opens **Marketplace** scoped to `grp01-rg`, where you can search for any Azure service **(1)**:

![Azure Portal Resource Group Create Marketplace](assets/portal-rg-create-blade.png)

> **Screenshot guide:** **1** Search the Marketplace to create a resource directly inside `grp01-rg`.

2. Now create a **Network Security Group (NSG)** for Module 2:
   - In the top search bar **(1)**, type **`Network security groups`**, and under **Services** click **`Network security group`** **(2)** *(avoid clicking `Flow log` or `Marketplace`)*.

![Azure Portal Search Network Security Group](assets/portal-nsg-search.png)

> **Screenshot guide:** **1** Type `Network security groups` in the top search bar · **2** Under **Services**, click **Network security group**.

   - On the **Network security groups** blade, click **+ Create** **(1)**.

![Azure Portal Network Security Groups List](assets/portal-nsg-list.png)

> **Screenshot guide:** **1** Click **+ Create** to open the NSG creation wizard.

   - On the **Basics** tab:
     - **Subscription:** `MSDN`
     - **Resource group:** your group's RG (`$RG`) **(1)**
     - **Name:** `grp0X-<user>-nsg` (e.g., `grp01-user01-nsg`) **(2)**
     - **Region:** `Central India` **(3)**
     - Click **Next : Tags >** **(4)**.

![Azure Portal Create NSG](assets/portal-create-nsg.png)

> **Screenshot guide:** **1** Select your group's **Resource group** (`grp01-rg`) · **2** Enter **Name** (`grp0X-<user>-nsg`) · **3** Select **Region** (`Central India`) · **4** Click **Next : Tags >**.

   - On the **Tags** tab **(1)**:
     1. Confirm you are on the **Tags** tab **(1)**.
     2. Enter **Name** = `purpose` **(2)**.
     3. Enter **Value** = `training` **(3)**.
     4. Click **Review + create** **(4)** (or **Next : Review + create >**).

![Azure Portal Create NSG Tags Tab](assets/portal-create-nsg-tags.png)

> **Screenshot guide:** **1** Confirm the **Tags** tab is active · **2** Enter **Name** = `purpose` · **3** Enter **Value** = `training` · **4** Click **Review + create**.

   - On the **Review + create** tab:
     1. Confirm the green **Validation passed** banner appears **(1)**.
     2. Review your **Basics** (`MSDN`, `grp01-rg`, `Central India`, `grp01-user01-nsg`) and **Tags** (`purpose: training`) **(2)**.
     3. Click **Create** **(3)** at the bottom left.

![Azure Portal NSG Review and Create](assets/portal-nsg-review-create.png)

> **Screenshot guide:** **1** Confirm **Validation passed** · **2** Verify Resource group, Region, Name, and `purpose: training` tag · **3** Click **Create**.

   - Wait ~15 seconds for **Your deployment is complete** **(1)**, then click **Go to resource** **(2)** to open your new NSG.

![Azure Portal NSG Deployment Complete](assets/portal-nsg-deploy-complete.png)

> **Screenshot guide:** **1** Wait for **Your deployment is complete** · **2** Click **Go to resource** to open your new NSG (`grp0X-<user>-nsg`).

<details>
<summary>Optional: Create and tag the NSG using Azure CLI</summary>

```powershell
az network nsg create -g $RG -n $Nsg -l $Region --tags purpose=training
az network nsg update -g $RG -n $Nsg --set tags.lab=day01 --query "{name:name, tags:tags}" -o json
```

Expected output:
```json
{
  "name": "grp01-user01-nsg",
  "tags": {
    "lab": "day01",
    "purpose": "training"
  }
}
```

</details>

### 3. Add a tag in the Azure Portal

> **Where you run this:** Azure Portal  
> **Who does this:** **All 5 members** (each tags their own NSG)

1. On your new NSG (`grp0X-<user>-nsg`), click **Tags** **(1)** in the left menu.
2. On the second row (below `purpose : training`), enter **Name** = `lab` **(2)**.
3. Enter **Value** = `day01` **(3)**.
4. Click **Apply** **(4)** at the bottom.
5. Confirm both `purpose : training` and `lab : day01` appear—adding a tag keeps existing tags intact (tags organize resources and never grant permissions).

![Azure Portal NSG Add Lab Tag](assets/portal-nsg-tags-lab.png)

> **Screenshot guide:** **1** Open **Tags** in the left menu · **2** Enter **Name** = `lab` on the new row · **3** Enter **Value** = `day01` · **4** Click **Apply** to merge the tag without overwriting `purpose: training`.

<details>
<summary>Optional: Inspect and merge tags using Azure PowerShell</summary>

```powershell
Get-AzResource -ResourceGroupName $RG | Select-Object Name, ResourceType
$resource = Get-AzResource -ResourceGroupName $RG -Name $Nsg -ResourceType Microsoft.Network/networkSecurityGroups -ErrorAction Stop
Update-AzTag -ResourceId $resource.ResourceId -Tag @{lab='day01'} -Operation Merge -ErrorAction Stop
(Get-AzResource -ResourceId $resource.ResourceId).Tags
```

Expected output:
```text
Name     : grp01-user01-nsg
Tags     : {[lab, day01], [purpose, training]}
```

</details>

Keep all resources created in M01—we need the NSG in M02.

---

<a id="lab-m02"></a>

## M02 — Azure Networking (90 min)

![M02 Azure Networking](assets/M02.png)
![Network Architecture](assets/network-map.png)

> **What each student does in M02:**
> - **All 5 Members (Individual):** Create your own Practice VNet (`grp0X-<user>-vnet`).
> - **Member 1 (Active Lead):** Verify Private DNS (`grp0X-iis` in `training.internal`), add `allow-probe-http` (Priority `200`), attach `$Nsg` to `$TargetVM` NIC, then test & toggle `deny-probe-http` (Priority `100`).
> - **Member 2 & 3 (Portal & Network Watcher):** Verify the DNS A-record, Virtual Network Link (`shared-link`), NSG priority order, and run **Network Watcher → IP flow verify** before/during/after the deny rule.
> - **Member 4 & 5 (Client Test & Evidence):** Observe/run `Resolve-DnsName` + `Test-NetConnection` on `shared-probe` and record all 3 states in `reference/evidence.md`.

Now that our account and NSG are ready, let's understand the **4 Azure networking building blocks** we configure in this module:

- **Virtual Network (VNet) & Subnets:** A VNet is your isolated private IP network in Azure (e.g., `10.40.0.0/16`), carved into smaller **subnets** (`10.40.2.0/24` for testers, `10.40.11.0/24` for Group 1 IIS) so different tiers stay cleanly separated.
- **Network Security Group (NSG):** Azure's stateful packet filter attached to a VM's **Network Interface (NIC)** or a subnet. Each inbound/outbound rule checks **Source IP**, **Destination IP**, **Port**, **Protocol**, **Action (`Allow` / `Deny`)**, and **Priority** (`100` wins before `200`).
- **Private DNS Zone vs. Public DNS Zone:** A **Public DNS zone** resolves internet names (like `contoso.com`) globally for anyone on the internet. A **Private DNS zone** (like `training.internal`) works **only inside linked VNets** so internal servers resolve private `10.x.x.x` IPs without exposing names publicly.
- **Recordset & Virtual Network Link (Why both matter):** Inside a Private DNS zone, a **Recordset (A-record)** maps a hostname to its private IP (e.g., `grp01-iis` → `10.40.11.4`). However, DNS records alone do nothing until a **Virtual Network Link** (`shared-link`) attaches the Private DNS zone to `shared-vnet`. **What happens if either is missing?** Without the **VNet Link**, VMs ask Azure DNS for `grp01-iis.training.internal` and get *Non-existent domain (NXDOMAIN)* even when the A-record exists; without the **A-record**, DNS returns nothing for that server name; and even when DNS resolves perfectly, an **NSG Deny rule** still blocks TCP port `80`!

### 1. Create a practice VNet and add a QA subnet

> **Where you run this:** Azure Portal  
> **Who does this:** **All 5 members** (each creates their own isolated `grp0X-<user>-vnet` + `qa-lab` subnet)

*Why create a Practice VNet?* Think of this as your personal sandbox network so you can practice creating a VNet and non-overlapping subnets without touching `shared-vnet` (where Bastion and the live IIS VMs run). *(If your group is short on time, your trainer may mark this step optional.)*

1. In the top search bar, search for **Virtual networks** → click **+ Create**.
2. On the **Basics** tab, select **Subscription = `MSDN`**, **Resource group = `$RG` (`grp01-rg`)** **(1)**, **Virtual network name = `grp0X-<user>-vnet` (`grp01-user01-vnet`)** **(2)**, and **Region = `Central India`** **(3)**.
3. Click **Next** **(4)** until the **Address space** (**IP addresses**) tab:
   - On the **Address space** tab **(1)**, click **+ Add a subnet** **(2)** if needed, set **Starting address** to `10.50.0.0` **(3)** and **Size** to `/16` **(4)**, and add a subnet named **`practice`** (`10.50.1.0/24`).
4. Click **Review + create** **(5)** → **Create** → **Go to resource**. *(This practice VNet is intentionally isolated and not peered to `shared-vnet`.)*

![Azure Portal Create Virtual Network](assets/portal-create-vnet.png)

> **Screenshot guide:** **1** Select your group's **Resource group** (`grp01-rg`) · **2** Enter **Virtual network name** (`grp01-user01-vnet`) · **3** Select **Region** (`Central India`) · **4** Click **Next** to move to **Address space**.

![Azure Portal Create Virtual Network IP Addresses](assets/portal-vnet-ip.png)

> **Screenshot guide:** **1** **Address space** tab · **2** Click **+ Add a subnet** · **3** **Starting address** (`10.50.0.0`) · **4** **Size** (`/16`) · **5** Click **Review + create**.
5. Inside your new practice VNet (`grp0X-<user>-vnet`), go to **Settings → Subnets** **(1)** in the left menu → click **+ Subnet** **(2)** → enter **Name = `qa-lab`**, **Starting address = `10.50.2.0`**, **Size = `/24`** → click **Add**.
6. Also inspect our main working VNet (`shared-vnet`, `10.40.0.0/16`, in `shared-net-rg`) → **Settings → Subnets** **(1)**, which connects `AzureBastionSubnet`, the `probe` subnet, and all 4 group subnets (`grp01-subnet`–`grp04-subnet`) **(3)** so Bastion and `shared-probe` can reach your IIS VM over private IPs without peering.

![Azure Portal Shared VNet Subnets](assets/portal-vnet-subnets.png)

> **Screenshot guide:** **1** Open **Settings → Subnets** · **2** Click **+ Subnet** (when adding `qa-lab` to your practice VNet) · **3** Inspect the 6 subnets inside `shared-vnet`.

<details>
<summary>Optional: Create the practice VNet and qa-lab subnet using Azure CLI</summary>

```powershell
az network vnet create -g $RG -n $PracticeVNet -l $Region --address-prefixes 10.50.0.0/16 --subnet-name practice --subnet-prefixes 10.50.1.0/24
az network vnet subnet create -g $RG --vnet-name $PracticeVNet -n qa-lab --address-prefixes 10.50.2.0/24 -o table
```

Expected output:
```text
AddressPrefix    Name    PrivateEndpointNetworkPolicies    PrivateLinkServiceNetworkPolicies    ProvisioningState    ResourceGroup
---------------  ------  --------------------------------  -----------------------------------  -------------------  ---------------
10.50.2.0/24     qa-lab  Disabled                          Enabled                              Succeeded            grp01-rg
```

</details>

### 2. Verify Private DNS (`training.internal`, Recordsets & VNet Link)

> **Where you run this:** Azure Portal  
> **Who does this:** **Member 1 (Active Lead)** and **Members 2–5** verify `grp0X-iis` and `shared-link` in `training.internal` (before running connectivity tests)

1. In the **Azure Portal**, type **`Private DNS zones`** in the top search bar **(1)** and click **`Private DNS zones`** under **Services** **(2)** *(not `DNS zones`, which is for public DNS)*.

![Azure Portal Search Private DNS Zones](assets/portal-private-dns-search.png)

> **Screenshot guide:** **1** Type `Private DNS zones` in the top search bar · **2** Under **Services**, click **Private DNS zones**.

2. On the **Private DNS zones** list, click **`training.internal`** (in `shared-net-rg`) **(1)**.

![Azure Portal Private DNS Zones List](assets/portal-private-dns-list.png)

> **Screenshot guide:** **1** Click `training.internal` (`shared-net-rg`, `MSDN`).

3. Open **DNS Management → Recordsets** **(1)** and confirm your group's A-record (`grp01-iis` .. `grp04-iis` → `10.40.1X.4`) is present **(2)**. *(Why? The Recordset maps the hostname to your VM's private IP. You also have `Private DNS Zone Contributor` on `training.internal` if you want to add a personal test record like `grp01-user01` → `$TargetIP`.)*

![Azure Portal Private DNS Recordsets](assets/portal-private-dns.png)

> **Screenshot guide:** **1** Open **Recordsets** · **2** Verify `grp0X-iis` A-record points to `10.40.1X.4`.

4. Click **Virtual Network Links** **(1)** in the left menu and confirm `shared-link` shows **Link Status = `Completed`** and **Virtual Network = `shared-vnet`** **(2)**. *(Why? Without this link, VMs inside `shared-vnet` would not know `training.internal` belongs to them.)*

![Azure Portal Private DNS Virtual Network Links](assets/portal-private-dns-vnets.png)

> **Screenshot guide:** **1** Open **Virtual Network Links** · **2** Confirm `shared-link` connects `training.internal` to `shared-vnet` (`Completed`).

<details>
<summary>Optional: Inspect or add a Private DNS A-record using Azure CLI</summary>

```powershell
az network private-dns record-set a show -g shared-net-rg -z training.internal -n $TargetVM --query aRecords -o table
# Optional personal test record:
# az network private-dns record-set a add-record -g shared-net-rg -z training.internal -n "$TargetVM-test" -a $TargetIP
```

</details>

### 3. Attach your NSG and allow traffic from the Client Test subnet

> **Where you run this:** Azure Portal  
> **Who does this:** **Member 1 (Active Lead)** adds `allow-probe-http` (Priority `200`) and attaches `$Nsg` to `grp0X-iisVMNic`; **Members 2–5** verify the rules and NIC association in Azure Portal

*(Do this step **before** running the connectivity test so your firewall explicitly permits port `80` from `shared-probe` and is bound to your VM NIC.)*

1. Open your NSG (`$Nsg`, inside `$RG`) → in the left menu click **Settings → Inbound security rules** **(1)** → click **+ Add** **(2)** and inspect the priority order in the rule table **(3)**:
   - **Source:** `IP Addresses`
   - **Source IP addresses/CIDR ranges:** `10.40.2.0/24` (the `probe` subnet)
   - **Source port ranges:** `*`
   - **Destination:** `IP Addresses`
   - **Destination IP addresses/CIDR ranges:** your group's IIS VM private IP (`$TargetIP`, e.g., `10.40.11.4` for Group 1, `10.40.12.4` for Group 2, `10.40.13.4` for Group 3, `10.40.14.4` for Group 4)
   - **Service:** `Custom`
   - **Destination port ranges:** `80`
   - **Protocol:** `TCP`
   - **Action:** `Allow`
   - **Priority:** `200`
   - **Name:** `allow-probe-http`
   - Click **Add**.

![Azure Portal NSG Inbound Security Rules](assets/portal-nsg-inbound-rules.png)

> **Screenshot guide:** **1** Open **Inbound security rules** · **2** Click **+ Add** · **3** Lower **Priority** numbers are evaluated first.

![Azure Portal Add Inbound Security Rule](assets/portal-nsg-add-rule.png)

> **Screenshot guide:** After entering **Source** (`10.40.2.0/24`), **Destination** (`10.40.1X.4`), and **Destination port ranges** (`80`): **1** Select **Protocol = TCP** · **2** Select **Action = Allow** · **3** Enter **Priority = `200`** · **4** Enter **Name = `allow-probe-http`** · **5** Click **Add**.

2. Now attach this NSG to your group's IIS VM NIC:
   - Open **Virtual machines** → `$TargetVM` (`grp0X-iis`).
   - Click **Networking → Network settings** **(1)**.
   - Click the **Network interface** link (`grp0X-iisVMNic`) **(2 / 3)**.
   - In the NIC left menu, click **Settings → Network security group**.
   - Click **Edit**, select your NSG (`$Nsg`), and click **Save**. *(Attaching at the VM's NIC protects your group's VM directly inside `$RG` without needing write access to `shared-vnet`.)*

![Azure Portal VM Network Settings](assets/portal-vm-nic-nsg.png)

> **Screenshot guide:** **1** Open **Networking → Network settings** · **2–3** Click your VM's **Network interface** (`grp0X-iisVMNic`) to attach the NSG.

![Azure Portal NIC Attach Network Security Group](assets/portal-nic-attach-nsg.png)

> **Screenshot guide:** **1** Open **Settings → Network security group** on `grp0X-iisVMNic` · **2** Open the dropdown and select your NSG (`grp0X-<user>-nsg`).

![Azure Portal NIC Save Network Security Group](assets/portal-nic-attach-nsg-save.png)

> **Screenshot guide:** **1** Confirm `grp0X-<user>-nsg` is selected · **2** Click the enabled **Save** button.

<details>
<summary>Optional: Configure and attach the NSG rule to the VM NIC using Azure CLI</summary>

```powershell
az network nsg rule create -g $RG --nsg-name $Nsg -n allow-probe-http --priority 200 --source-address-prefixes $ProbeCIDR --destination-address-prefixes $TargetIP --destination-port-ranges 80 --source-port-ranges '*' --protocol Tcp --access Allow --direction Inbound -o table
$nicName = az vm show -g $RG -n $TargetVM --query "networkProfile.networkInterfaces[0].id" -o tsv | Split-Path -Leaf
az network nic update -g $RG -n $nicName --network-security-group $Nsg --query "{nic:name, nsg:networkSecurityGroup.id}" -o json
```

Expected output:
```text
Access    Direction    Name              Priority    Protocol
--------  -----------  ----------------  ----------  ----------
Allow     Inbound      allow-probe-http  200         Tcp
```

</details>

### 4. Test DNS, TCP port 80, HTTP 200, then test an intentional block and recover

> **Where you run this:** **Azure VM (Client Test VM `shared-probe` via Azure Bastion)**, then Azure Portal  
> **Who does this:** **Member 1 (Active Lead)** tests `shared-probe` and toggles `deny-probe-http`; **Members 2–5** verify DNS/HTTP pass and run **Network Watcher → IP flow verify** (`Allowed` → `Denied` → `Allowed`)

> **Switch to Azure VM — Client Test VM (`shared-probe` via Azure Bastion) or Network Watcher:**
> Windows Server allows up to **2 concurrent Bastion/RDP sessions** on `shared-probe`, so your trainer will either run this on the projector or have 1 group Active Lead connect at a time via **Azure Portal → Virtual machines → `shared-probe` → Connect → Bastion**. *(All 4 groups can also verify NSG Allow/Deny anytime in **Azure Portal → Network Watcher → IP flow verify**.)*
> Never copy your Azure CLI login to the Client Test VM.

1. First verify all three layers (**DNS name resolution → TCP port 80 → HTTP response**) pass with `allow-probe-http` attached. Before running inside **`shared-probe`**, set your group's target values in PowerShell (because `shared-probe` is a clean Windows VM without your Cloud Shell variables):

| Group | `$TargetDNS` | `$TargetIP` |
|---|---|---|
| **Group 1** | `grp01-iis.training.internal` | `10.40.11.4` |
| **Group 2** | `grp02-iis.training.internal` | `10.40.12.4` |
| **Group 3** | `grp03-iis.training.internal` | `10.40.13.4` |
| **Group 4** | `grp04-iis.training.internal` | `10.40.14.4` |

```powershell
# Example for Group 1 (replace with your group's values from the table above):
$TargetDNS = "grp01-iis.training.internal"
$TargetIP  = "10.40.11.4"

Resolve-DnsName $TargetDNS
Test-NetConnection $TargetIP -Port 80
Invoke-WebRequest "http://$TargetDNS/" -UseBasicParsing | Select-Object StatusCode
```

You should see the private IP address, `TcpTestSucceeded : True`, and `StatusCode : 200`.

![Client Test VM DNS and HTTP Check](assets/m02-probe-dns-http.png)

2. Next, add a higher-priority `Deny` rule (`priority 100`, which beats `200`) to simulate a misconfigured firewall. In the **Azure Portal**, open your NSG (`$Nsg`) → **Inbound security rules** → **+ Add**:
   - **Source:** `IP Addresses`
   - **Source IP addresses/CIDR ranges:** `10.40.2.0/24`
   - **Destination:** `IP Addresses`
   - **Destination IP addresses/CIDR ranges:** your group's IIS VM private IP (e.g., `10.40.11.4` for Group 1)
   - **Destination port ranges:** `80`
   - **Protocol:** `TCP`
   - **Action:** `Deny`
   - **Priority:** `100`
   - **Name:** `deny-probe-http`
   - Click **Add**.

![Azure Portal Add Deny Inbound Security Rule](assets/portal-nsg-add-deny-rule.png)

> **Screenshot guide:** **1** Notice `allow-probe-http` (`Priority 200`) is already in the table · **2** Select **Action = Deny** · **3** Enter **Priority = `100`** (beats `200`) · **4** Enter **Name = `deny-probe-http`** · **5** Click **Add**.

<details>
<summary>Optional: Add the temporary deny rule using Azure CLI</summary>

```powershell
az network nsg rule create -g $RG --nsg-name $Nsg -n deny-probe-http --priority 100 --source-address-prefixes $ProbeCIDR --destination-address-prefixes $TargetIP --destination-port-ranges 80 --source-port-ranges '*' --protocol Tcp --access Deny --direction Inbound -o none
az network nsg rule list -g $RG --nsg-name $Nsg -o table
```

Expected output:
```text
Name              Priority    SourcePortRanges    DestinationPortRanges    Protocol    Access    Direction
----------------  ----------  ------------------  -----------------------  ----------  --------  -----------
deny-probe-http   100         *                   80                       Tcp         Deny      Inbound
allow-probe-http  200         *                   80                       Tcp         Allow     Inbound
```

</details>

> **Switch to Azure VM — Client Test VM (`shared-probe` via Azure Bastion) or Network Watcher:**
> Run `Resolve-DnsName $TargetDNS` and `Test-NetConnection $TargetIP -Port 80`. Notice that **DNS still resolves**, but **TCP port 80 now fails** (`TcpTestSucceeded : False`).
> *All 4 groups can also verify this simultaneously in **Azure Portal → Network Watcher → Network diagnostic tools → IP flow verify** **(1)**:* select **Virtual machine = `$TargetVM`** **(2)**, **Network interface = `grp0X-iisVMNic`** **(3)**, **Protocol = `TCP`** **(4)**, **Direction = `Inbound`** **(5)**, **Local IP = `$TargetIP`**, **Local port = `80`**, **Remote IP = `10.40.2.4`**, **Remote port = `50000`**, and click **Check** — it should report **Access: Denied** by `deny-probe-http`.

![Azure Portal Network Watcher IP Flow Verify](assets/portal-ip-flow-verify.png)

> **Screenshot guide:** **1** Open **IP flow verify** · **2** Select **Virtual machine** · **3** Confirm **Network interface** · **4** Select **TCP** · **5** Select **Inbound**.

Now return to the **Azure Portal**, open your NSG (`$Nsg`) → **Inbound security rules**, select **`deny-probe-http`**, and click **Delete** to restore traffic.

<details>
<summary>Optional: Delete the temporary deny rule using Azure CLI</summary>

```powershell
az network nsg rule delete -g $RG --nsg-name $Nsg -n deny-probe-http
az network nsg rule list -g $RG --nsg-name $Nsg --query "[].{Name:name,Priority:priority,Access:access}" -o table
```

Expected output:
```text
Name              Priority    Access
----------------  ----------  --------
allow-probe-http  200         Allow
```

</details>

Switch back to the **Client Test VM (Bastion)** and run `Test-NetConnection $TargetIP -Port 80` and `Invoke-WebRequest "http://$TargetDNS/" -UseBasicParsing`—both should pass again (`True` and `200`).

![Client Test VM Blocked vs Recovered](assets/m02-probe-blocked-recovered.png)

---

<a id="lab-m03"></a>

## M03 — Identity and Access (90 min)

![M03 Identity and Access](assets/M03.png)
![Identity Architecture](assets/identity-map.png)

> **What each student does in M03:**
> - **All 5 Members (Individual):** In Azure Portal, check **IAM → View my access** on your own `grp0X-rg` (`Contributor`) and another group's RG (`Reader`—confirm write is blocked).
> - **Member 2 (Active Lead):** Confirm/enable System-Assigned Managed Identity on `grp0X-iis` and run the IMDS + Blob read check via **Azure Bastion**.
> - **Member 1, 3, 4, 5:** Verify the VM's `Storage Blob Data Reader` role assignment in Portal IAM and record the `200` + `identity-ok` proof (never the token) in `reference/evidence.md`.

With our network working, let's solve a common security problem: how does an application running on a VM read a private file in Azure Storage **without storing any password or access key in its config files**?

The answer is **Managed Identity**. First, we will check what our own user account is allowed (and blocked) from reading using **RBAC (Role-Based Access Control)**. Then we will turn on a Managed Identity for the IIS Target VM and use it to read a private blob.

### 1. Check allowed vs read-only access

> **Where you run this:** Azure Portal  
> **Who does this:** **All 5 members** (each checks **IAM → View my access** on `$RG` and `$DeniedRG`)

1. Open your group's resource group (`$RG`, e.g. `grp01-rg`) → **Access control (IAM)** **(1)** → **View my access** **(2)**. You should see **Contributor** (you can view and edit resources here).
2. Now open another group's resource group (`$DeniedRG`, e.g. `grp02-rg`) → **Access control (IAM)** **(1)** → **View my access** **(2)**. You can **see** their resources (`Reader`), but if you try to add a tag or create a resource in `$DeniedRG`, Azure blocks you with an authorization error—proving RBAC isolates write access per group.

![Azure Portal Resource Group IAM](assets/portal-rg-iam.png)

> **Screenshot guide:** **1** Open **Access control (IAM)** · **2** Click **View my access** to inspect your role (`Contributor` on your group's RG vs `Reader` on other groups).

![Azure Portal View My Access Panel](assets/portal-rg-iam-my-access.png)

> **Screenshot guide:** **1** Confirm your assigned role (`Contributor` on your group's RG vs `Reader` on other groups).

<details>
<summary>Optional: Check allowed vs read-only access using Azure CLI</summary>

```powershell
az account show --query '{user:user.name,tenant:tenantId}' -o table
az group show -n $RG --query id -o tsv
# Trying to create a tag or NSG in another group's RG should fail with AuthorizationFailed:
az network nsg create -g $DeniedRG -n test-denied-nsg -l $Region
```

Expected output:
```text
User                            Tenant
------------------------------  ------------------------------------
user01@attt21.onmicrosoft.com   <your-tenant-id>

ERROR: (AuthorizationFailed) The client 'user01@attt21.onmicrosoft.com' with object id '...' does not have authorization to perform action 'Microsoft.Network/networkSecurityGroups/write' over scope '/subscriptions/.../resourceGroups/grp02-rg/...'.
```

</details>

### 2. Turn on Managed Identity on the IIS Target VM

> **Where you run this:** Azure Portal  
> **Who does this:** **Member 2 (Active Lead)** verifies System-Assigned Identity on `grp0X-iis`; **Members 1, 3, 4, 5** verify `Storage Blob Data Reader` in `grp0Xnd26st` IAM

1. Open your group's **IIS Target VM** (`$TargetVM`, e.g., `grp01-iis`) in the **Azure Portal** and review **Overview** **(1)** (notice **Connect → Bastion** **(2)** is also in the left menu).

![Azure Portal IIS Target VM Overview](assets/portal-vm-grp01-iis.png)

> **Screenshot guide:** **1** Confirm `grp01-iis` details (`grp01-rg`, `Central India`, `shared-vnet/grp01-subnet`) · **2** **Connect → Bastion** is used in Step 3.

2. In the left menu, click **Security → Identity** **(1)** → under **System assigned**, confirm **Status** is **On** **(2)** (or turn it **On** and click **Save**).
3. Click **Azure role assignments** **(3)** and confirm **`Storage Blob Data Reader`** is assigned on your group's storage account (`grp0Xnd26st`) **(1)**.

![Azure Portal VM Managed Identity](assets/portal-vm-identity.png)

> **Screenshot guide:** **1** Open **Security → Identity** · **2** Confirm **System assigned Status = On** · **3** Click **Azure role assignments** to verify storage access.

![Azure Portal VM Azure Role Assignments](assets/portal-vm-identity-roles.png)

> **Screenshot guide:** **1** Confirm **Storage Blob Data Reader** is assigned on `grp0Xnd26st` for `grp0X-iis`.

<details>
<summary>Optional: Enable Managed Identity using Azure CLI</summary>

```powershell
az vm identity assign -g $RG -n $TargetVM
az vm identity show -g $RG -n $TargetVM --query '{principal:principalId,type:type}' -o table
```

Expected output:
```text
Principal                             Type
------------------------------------  --------------
6edb6b0e-36b0-4767-ba0c-62728f499a76  SystemAssigned
```

</details>

> **Note:** Azure Windows VM computer names have a **15-character limit**, so target VM names are kept short (for example, `grp01-iis`).

### 3. Read a private Blob using the VM's identity

> **Where you run this:** **Azure VM — IIS Target VM (via Azure Bastion)**  
> **Who does this:** **Member 2 (Active Lead)** runs the IMDS + Blob read check via Bastion; **Members 1, 3, 4, 5** follow along and record `200` + `identity-ok` in `reference/evidence.md`

Open **Azure Portal → Virtual machines → your IIS Target VM → Connect → Bastion** and open PowerShell on the VM.

Inside the VM, we ask Azure's local metadata service (`169.254.169.254`, also called IMDS) for a short-lived token for Azure Storage, then use that token to download `proof.txt`. Never print or save the token itself.

First set `$IdentityStorage` for your group (because `grp0X-iis` is a clean Windows VM without your Cloud Shell variables):

| Group | `$IdentityStorage` |
|---|---|
| **Group 1** | `grp01nd26st` |
| **Group 2** | `grp02nd26st` |
| **Group 3** | `grp03nd26st` |
| **Group 4** | `grp04nd26st` |

```powershell
# Example for Group 1 (replace with your group's storage account from the table above):
$IdentityStorage = "grp01nd26st"

$token = (Invoke-RestMethod -Headers @{Metadata='true'} -Uri 'http://169.254.169.254/metadata/identity/oauth2/token?api-version=2018-02-01&resource=https%3A%2F%2Fstorage.azure.com%2F').access_token
try {
  $headers = @{Authorization="Bearer $token"; 'x-ms-version'='2021-12-02'; 'x-ms-date'=[DateTime]::UtcNow.ToString('R')}
  $response = Invoke-WebRequest -UseBasicParsing -Headers $headers -Uri "https://$IdentityStorage.blob.core.windows.net/identity-proof/proof.txt"
  $response.StatusCode
  $response.Content
} finally { Remove-Variable token,headers -ErrorAction SilentlyContinue }
```

You should see `200` and `identity-ok`. If you get `403`, wait a minute for RBAC propagation or ask your trainer to check the role scope.

![IIS Target VM IMDS Blob Read](assets/m03-imds-blob-read.png)

---

<a id="lab-m04"></a>

## M04 — Modern and Legacy Application Hosting (180 min)

![M04 Application Hosting](assets/M04.png)
![Release Architecture](assets/release-map.png)

> **What each student does in M04:**
> - **Member 3 (Active Lead):** Deploy `orderdesk-v1.zip` → `v2` → rollback `v1` on `grp0X-nd26-app`, and switch `OrderDeskLab` physical path (`v1` → `v2` → `v1`) on `grp0X-iis` via **Azure Bastion**.
> - **Member 1 & 2 (Browser Testers):** Open `$AppUrl/health` and `$AppUrl/api/orders` in your browser after each deploy to confirm `v1` → `v2` → `v1`.
> - **Member 4 & 5 (IIS & Evidence):** Verify IIS `http://localhost/Default.aspx` (on Bastion or `shared-probe`) and record all 6 release results in `reference/evidence.md`.

Now we are ready to ship **OrderDesk**! In real companies, teams often maintain both **modern .NET** apps (hosted on **Azure App Service** where Azure manages the OS) and **older .NET Framework 4.8** apps (hosted on **Windows Server + IIS** where you manage the server).

Today we will deploy **both**—starting with `v1`, upgrading to `v2`, and practicing a safe **rollback to `v1`** on each platform.

### Part A — Modern .NET 10 API on Azure App Service

> **Where you run this:** Azure Portal (Kudu Zip Push Deploy + Browser) — or optionally Azure Cloud Shell / CLI  
> **Who does this:** **Member 3 (Active Lead)** deploys `v1` → `v2` → `v1`; **All 5 members** open `$AppUrl/health` and `$AppUrl/api/orders` in their browser after each deploy

First, open your group's App Service (`$App`, e.g., `grp01-nd26-app`) in the **Azure Portal** → **Overview** (note the **Default domain**, e.g., `https://grp01-nd26-app.azurewebsites.net`) and **Settings → Configuration** to confirm **Status = Running** and Linux runtime (`DOTNETCORE:10.0`).

![Azure Portal App Service Overview](assets/portal-appservice-grp01.png)

> **Screenshot guide:** **1** Click **Browse** to open the live app · **2** Copy the **Default domain** (`$AppUrl`) · **3** Open **Settings** to manage configuration.

#### Deploy V1 and verify (Azure Portal UI)
1. In your App Service left menu, click **Development Tools → Advanced Tools** **(1)** → click **Go →** **(2)** (opens Kudu in a new tab).

![Azure Portal App Service Advanced Tools](assets/portal-appservice-kudu.png)

> **Screenshot guide:** **1** Open **Development Tools → Advanced Tools** · **2** Click **Go →** to launch Kudu.

2. In Kudu's top menu, click **Tools → Zip Push Deploy**.
3. Drag and drop **`day-01/orderdesk-v1.zip`** from your cloned repository onto the deploy area and wait for the deployment to finish.
4. Wait ~50–80 seconds for the Linux container to start, then open these URLs in your browser:
   - `$AppUrl/` → shows `OrderDesk`, `Release: v1`, and `View orders`
   - `$AppUrl/health` → expected: `{"status":"ok","release":"v1"}`
   - `$AppUrl/api/orders` → expected: `[{"id":101,"status":"Ready"},{"id":102,"status":"Pending"}]`

![OrderDesk Live Home Page](assets/orderdesk-home.png)
![OrderDesk Live Health API](assets/orderdesk-health.png)
![OrderDesk Live Orders API](assets/orderdesk-orders.png)

#### Upgrade to V2, then roll back to V1 (Azure Portal UI)
1. Repeat **Tools → Zip Push Deploy** with **`day-01/orderdesk-v2.zip`**, wait ~50–80 seconds, and verify `$AppUrl/health` returns `{"status":"ok","release":"v2"}`.
2. Open `$AppUrl/` in your browser and inspect the **V2 QA release upgrades**:
   - **Tab 1 (`1. Orders Queue`):** Search by Order ID, filter by status, or export the live order table using **Export CSV**.
   - **Tab 2 (`2. Create Test Order (QA)`):** Validate schema inputs (Order ID `> 100`, Customer Ref, Status) safely in the sandbox without altering backend contracts.
   - **Tab 3 (`3. API Contract Checker`):** Run one-click positive (`200 OK`) and negative (`/api/orders/999` → `404 Not Found`) API checks right in the browser to verify endpoint status codes and JSON payloads match expectations.

> **Why Are QA Tabs Inside `V2`—and Will Real End Users See Them?**
> **Create Test Order (QA)** and **API Contract Checker** are built in so developers and testers can verify API contracts quickly in class and QA environments. In **Production**, teams turn these internal panels off by setting App Service environment variable **`ENABLE_QA_TOOLS=false`** (or via **Azure App Configuration Feature Flags**), so real customers only see the clean **Orders Queue** storefront.

![OrderDesk V2 Enhanced QA Dashboard](assets/orderdesk-v2-features.png)
![OrderDesk V2 QA Order Validation Form](assets/orderdesk-v2-qa-form.png)

3. Now practice a safe **rollback**: deploy **`day-01/orderdesk-v1.zip`** again via **Zip Push Deploy**, wait ~50–80 seconds, and confirm `$AppUrl/health` returns `{"status":"ok","release":"v1"}` and `/api/orders` still returns orders `101` and `102`.

<details>
<summary>Optional: Deploy V1 → V2 → V1 and validate using Azure Cloud Shell / CLI</summary>

```powershell
# Deploy V1
az webapp deploy -g $RG -n $App --src-path ./orderdesk-v1.zip --type zip
./scripts/Test-OrderDeskRelease.ps1 -AppUrl $AppUrl -ExpectedRelease v1

# Upgrade to V2
az webapp deploy -g $RG -n $App --src-path ./orderdesk-v2.zip --type zip
./scripts/Test-OrderDeskRelease.ps1 -AppUrl $AppUrl -ExpectedRelease v2

# Roll back to V1
az webapp deploy -g $RG -n $App --src-path ./orderdesk-v1.zip --type zip
./scripts/Test-OrderDeskRelease.ps1 -AppUrl $AppUrl -ExpectedRelease v1
```

Expected output:
```text
{"status":"ok","release":"v1"}
{"value":[{"id":101,"status":"Ready"},{"id":102,"status":"Pending"}],"Count":2}
```

> **Live Azure Tip:** On Linux App Service (`B1`), containers take ~50–80 seconds to restart after `az webapp deploy`, so `Test-OrderDeskRelease.ps1` polls `/health` up to 16 times (80s) until the new release appears.

</details>

> **Bonus Concept — Zero-Downtime Deployment Slots (`Standard` / `Premium` Tier):** Here on `B1`, deploying a ZIP restarts the single app container (~50s). In production (`S1`+), teams deploy `v2` into a **`staging` deployment slot**, run smoke tests against the staging URL, and click **Swap** to move `v2` into production with **zero downtime**—and swap back in seconds if anything fails.
### Part B — Legacy ASP.NET Framework 4.8 on Windows IIS

> **Where you run this:** **Azure VM — IIS Target VM (via Azure Bastion)**, then verify from **Client Test VM (via Azure Bastion)**  
> **Who does this:** **Member 3 (Active Lead)** switches `OrderDeskLab` (`v1` → `v2` → `v1`) via Bastion; **Members 4 & 5** verify `Default.aspx` and record all 6 release results.

Open **Azure Portal → Virtual machines → your IIS Target VM → Connect → Bastion** and start an **elevated Windows PowerShell** window. (Do not run IIS commands on your laptop.)

#### Prepare the IIS Target VM

Install IIS and the required ASP.NET components:

```powershell
Install-WindowsFeature Web-WebServer,Web-Default-Doc,Web-Static-Content,Web-Http-Errors,Web-Http-Logging,Web-Filtering,Web-Net-Ext45,Web-Asp-Net45,Web-ISAPI-Ext,Web-ISAPI-Filter -IncludeManagementTools
```

Start IIS:

```powershell
Set-Service W3SVC -StartupType Automatic
Start-Service W3SVC
```

Download the application ZIP from GitHub and extract it:

```powershell
Invoke-WebRequest `
  -Uri "https://raw.githubusercontent.com/atingupta2005/azure-practical-training-3days-noida-2026/refs/heads/main/day-01/OrderDeskLab.zip" `
  -OutFile "C:\OrderDeskLab.zip"

Expand-Archive -Path "C:\OrderDeskLab.zip" -DestinationPath "C:\OrderDeskLab" -Force

Get-ChildItem C:\OrderDeskLab
```

Verify that both releases and their configuration files exist:

```powershell
foreach ($file in @(
    'C:\OrderDeskLab\v1\Default.aspx',
    'C:\OrderDeskLab\v1\Web.config',
    'C:\OrderDeskLab\v2\Default.aspx',
    'C:\OrderDeskLab\v2\Web.config'
)) {
    if (!(Test-Path $file -PathType Leaf)) {
        throw "Missing approved IIS release file: $file"
    }
}
```

Configure AppCmd and inspect the IIS website:

```powershell
$appcmd = "$env:windir\System32\inetsrv\appcmd.exe"

& $appcmd list site "OrderDeskLab"
```

If `OrderDeskLab` already exists, retain it. If this is a fresh VM and the website does not exist, create it:

```powershell
& $appcmd add site /name:"OrderDeskLab" /bindings:"http/*:80:" /physicalPath:"C:\OrderDeskLab\v1"
```

If the existing `Default Web Site` is occupying port 80, remove it before creating `OrderDeskLab`. Do not remove other existing websites.

Ensure the application pool uses the .NET Framework 4.x Integrated pipeline:

```powershell
& $appcmd set apppool "DefaultAppPool" /managedRuntimeVersion:v4.0 /managedPipelineMode:Integrated
```

Capture the original physical path:

```powershell
$originalPath = (& $appcmd list vdir "OrderDeskLab/" /text:physicalPath).Trim()

Write-Host "Original physical path: $originalPath"
```

#### Switch IIS to V1 and check it locally

```powershell
& $appcmd set vdir "OrderDeskLab/" /physicalPath:"C:\OrderDeskLab\v1"

iisreset

(Invoke-WebRequest 'http://localhost/Default.aspx' -UseBasicParsing).Content
```

Expected output should contain:

```text
OrderDesk Legacy
Release: v1
Order 101: Ready
Server time: [Dynamic UTC time]
```

Now verify V1 from your **Client Test VM (Bastion)** using:

```powershell
Invoke-WebRequest "http://$TargetDNS/Default.aspx" -UseBasicParsing
```

Here, `$TargetDNS` must contain the IIS Target VM's private IP address or private DNS name.

#### Switch IIS to V2 and verify

On the IIS Target VM:

```powershell
& $appcmd set vdir "OrderDeskLab/" /physicalPath:"C:\OrderDeskLab\v2"

iisreset

(Invoke-WebRequest 'http://localhost/Default.aspx' -UseBasicParsing).Content
```

Expected output should contain:

```text
OrderDesk Legacy
Release: v2
```

Now verify V2 from your **Client Test VM (Bastion)**:

```powershell
Invoke-WebRequest "http://$TargetDNS/Default.aspx" -UseBasicParsing
```

#### Finally, roll IIS back to V1 and verify

On the IIS Target VM:

```powershell
& $appcmd set vdir "OrderDeskLab/" /physicalPath:"C:\OrderDeskLab\v1"

iisreset

(Invoke-WebRequest 'http://localhost/Default.aspx' -UseBasicParsing).Content
```

Expected output should contain:

```text
OrderDesk Legacy
Release: v1
Order 101: Ready
```

Verify the final V1 release from your **Client Test VM (Bastion)**:

```powershell
Invoke-WebRequest "http://$TargetDNS/Default.aspx" -UseBasicParsing
```

#### Record the Six Verification Results

**Members 4 & 5** should record all six results in `reference/evidence.md`.

| No. | Release | Verification location | Expected result |
|---|---|---|---|
| 1 | V1 | IIS Target VM | HTTP 200, Release: v1 |
| 2 | V1 | Client Test VM | HTTP 200, Release: v1 |
| 3 | V2 | IIS Target VM | HTTP 200, Release: v2 |
| 4 | V2 | Client Test VM | HTTP 200, Release: v2 |
| 5 | V1 (Rollback) | IIS Target VM | HTTP 200, Release: v1 |
| 6 | V1 (Rollback) | Client Test VM | HTTP 200, Release: v1 |

![IIS OrderDeskLab Deploy and Rollback](assets/m04-iis-release-rollback.png)

**Note:** Remote verification requires inbound TCP port 80 to be allowed by both Windows Firewall and the Azure NSG attached to the IIS Target VM. Also, the Windows Server VM must have the .NET Framework 4.8 runtime installed; the IIS feature installation enables ASP.NET integration but does not independently install that runtime.

---
![IIS OrderDeskLab Deploy and Rollback](assets/m04-iis-release-rollback.png)

---

![Day 1 Wrap Up](assets/WRAP.png)

## End-of-Day Handoff

Before wrapping up Day 1:
- Confirm both **App Service** and **IIS** are back on **`v1`**.
- Keep all resource groups, NSGs, and the App Service intact—Day 2 builds directly on top of today's App Service!
- Record your results in [reference/evidence.md](reference/evidence.md) (see [reference/expected-outputs.md](reference/expected-outputs.md) and [reference/quick-reference.md](reference/quick-reference.md) if you need help).

## Scripts & Helpers Used Behind the Scenes

| File / Folder | How It Works |
|---|---|
| [scripts/preflight.ps1](scripts/preflight.ps1) | Verifies active Azure CLI (`az`) and Az PowerShell subscription/tenant match your group before `M01`. |
| [scripts/Test-OrderDeskRelease.ps1](scripts/Test-OrderDeskRelease.ps1) | Polls `/health` (`16` attempts, ~80s for Linux cold-start) and checks `/api/orders` returns `101` & `102` in `M04`. |
| [../shared/env/](../shared/env/README.md) | Pre-filled non-secret group configs (`learner-day01.grp01.ps1`–`grp04.ps1`) loaded by PowerShell helpers. |
| [modern-app/](modern-app/README.md) & [legacy-app/](legacy-app/README.md) | Source code for `.NET 10` OrderDesk (`v1`/`v2` with `ENABLE_QA_TOOLS` toggle) and Windows IIS `.NET 4.8` pages. |

## Quick Troubleshooting

| Module | What went wrong | First thing to check |
|---|---|---|
| **M01** | Wrong subscription or group | Run `./scripts/preflight.ps1` and check both `az account show` and `Get-AzContext`. |
| **M02** | DNS resolves, but TCP 80 fails | Check NSG rules on `$TargetSubnet` and remove only `deny-probe-http` if still present. |
| **M03** | Blob read returns `403` | Wait 1–2 minutes for RBAC propagation, or ask your trainer to check `Storage Blob Data Reader` scope. |
| **M04** | App Service still shows old version | Linux containers take ~50–80s to restart; re-run `./scripts/Test-OrderDeskRelease.ps1`. |
