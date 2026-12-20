# Day 1 Assets

Diagrams and visual references used in the Day 1 lab guide (`M01`–`M04`, 55 PNGs).

| File | Purpose |
|---|---|
| `START.png` | Day 1 starting baseline diagram |
| `WRAP.png` | Day 1 completion & handoff diagram |
| `M01.png` | Module 1 (Azure Fundamentals) overview diagram |
| `M02.png` | Module 2 (Networking) overview diagram |
| `M03.png` | Module 3 (Identity & Access) overview diagram |
| `M04.png` | Module 4 (Application Hosting) overview diagram |
| `bastion-architecture.png` | Single Azure Bastion + Shared VNet architecture for VM access |
| `network-map.png` | VNet, target/probe subnets, NSG, and Private DNS flow |
| `identity-map.png` | Entra ID, RBAC, and VM Managed Identity flow |
| `release-map.png` | Modern App Service and Legacy IIS V1/V2/rollback flow |
| `portal-cloudshell-open.png` | Annotated Portal screenshot of opening **Cloud Shell (`>_`)** and switching to PowerShell |
| `portal-directories-subscriptions.png` | Annotated Portal **Settings → Directories + subscriptions** (`M01`) |
| `portal-rg-grp01.png` | Annotated Portal overview of `grp01-rg` Resource Group (`M01`) |
| `portal-rg-resources.png` | Annotated `grp01-rg` Overview resources list & `+ Create` (`M01`) |
| `portal-rg-iam-blade.png` | Annotated `grp01-rg` **Access control (IAM)** blade (`M01`) |
| `portal-rg-tags-blade.png` | Annotated `grp01-rg` **Tags** blade (`M01`) |
| `portal-rg-create-blade.png` | Annotated `grp01-rg` **+ Create** Marketplace view (`M01`) |
| `portal-nsg-search.png` | Annotated top search bar selecting **Network security group** under Services (`M01`) |
| `portal-nsg-list.png` | Annotated **Network security groups** blade with `+ Create` (`M01`) |
| `portal-create-nsg.png` | Annotated Create NSG **Basics** tab (`M01`) |
| `portal-create-nsg-tags.png` | Annotated Create NSG **Tags** tab (`purpose=training`) (`M01`) |
| `portal-nsg-review-create.png` | Annotated Create NSG **Review + create** (`Validation passed`) (`M01`) |
| `portal-nsg-deploy-complete.png` | Annotated **Your deployment is complete → Go to resource** (`M01`) |
| `portal-nsg-tags-lab.png` | Annotated NSG **Tags** blade adding `lab=day01` (`M01`) |
| `portal-create-vnet.png` | Annotated Create VNet **Basics** tab (`grp01-rg`, `grp01-user01-vnet`) (`M02`) |
| `portal-vnet-ip.png` | Annotated Create VNet **Address space** tab (`M02`) |
| `portal-vnet-subnets.png` | Annotated `shared-vnet` **Settings → Subnets** (`M02`) |
| `portal-private-dns-search.png` | Annotated top search bar selecting **Private DNS zones** (`M02`) |
| `portal-private-dns-list.png` | Annotated **Private DNS zones** list showing `training.internal` (`M02`) |
| `portal-private-dns.png` | Annotated `training.internal` **Recordsets** (`grp01-iis` A-record) (`M02`) |
| `portal-private-dns-vnets.png` | Annotated `training.internal` **Virtual Network Links** (`shared-link` → `shared-vnet`) (`M02`) |
| `m02-probe-dns-http.png` | `shared-probe` PowerShell output for `Resolve-DnsName`, TCP 80, and HTTP 200 (`M02`) |
| `portal-nsg-inbound-rules.png` | Annotated NSG **Inbound security rules** list (`M02`) |
| `portal-nsg-add-rule.png` | Annotated **Add inbound security rule** (`allow-probe-http`, Priority 200) (`M02`) |
| `portal-vm-nic-nsg.png` | Annotated `grp01-iis` **Network settings** / NIC link (`M02`) |
| `portal-nic-attach-nsg.png` | Annotated `grp01-iisVMNic` NSG dropdown selecting `grp01-user01-nsg` (`M02`) |
| `portal-nic-attach-nsg-save.png` | Annotated `grp01-iisVMNic` with NSG selected and **Save** enabled (`M02`) |
| `portal-nsg-add-deny-rule.png` | Annotated **Add inbound security rule** (`deny-probe-http`, Priority 100) (`M02`) |
| `portal-ip-flow-verify.png` | Annotated Network Watcher **IP flow verify** (`M02`) |
| `m02-probe-blocked-recovered.png` | `shared-probe` output comparing Priority 100 Deny vs Priority 200 Allow recovery (`M02`) |
| `portal-rg-iam.png` | Annotated `grp01-rg` **Access control (IAM)** (`M03`) |
| `portal-rg-iam-my-access.png` | Annotated **View my access** role assignments panel (`M03`) |
| `portal-vm-grp01-iis.png` | Annotated `grp01-iis` VM **Overview** (`M03`) |
| `portal-vm-identity.png` | Annotated `grp01-iis` System-Assigned Managed Identity (`M03`) |
| `portal-vm-identity-roles.png` | Annotated **Azure role assignments** (`Storage Blob Data Reader`) (`M03`) |
| `portal-bastion-grp01-iis.png` | Annotated `grp01-iis` → **Connect → Bastion** (`M01`–`M04`) |
| `m03-imds-blob-read.png` | `grp01-iis` IMDS token request & private Blob read returning `200` + `identity-ok` (`M03`) |
| `portal-appservice-grp01.png` | Annotated `grp01-nd26-app` App Service **Overview** (`M04`) |
| `portal-appservice-kudu.png` | Annotated `grp01-nd26-app` **Advanced Tools / Kudu** (`M04`) |
| `orderdesk-home.png` | Live browser screenshot of upgraded OrderDesk UI (`Release: v1`) (`M04`) |
| `orderdesk-v2-features.png` | Live browser screenshot of OrderDesk `v2` QA Queue, Export CSV, and tabs (`M04`) |
| `orderdesk-v2-qa-form.png` | Live browser screenshot of OrderDesk `v2` QA Order Validation Form (`M04`) |
| `orderdesk-health.png` | Live browser screenshot of `/health` JSON response (`M04`) |
| `orderdesk-orders.png` | Live browser screenshot of `/api/orders` JSON response (`M04`) |
| `m04-iis-release-rollback.png` | `grp01-iis` PowerShell output showing IIS `OrderDeskLab` `v1 → v2 → v1` rollback (`M04`) |
