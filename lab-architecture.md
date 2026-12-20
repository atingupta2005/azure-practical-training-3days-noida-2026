# Lab Architecture, Ownership & Classroom Big Picture

Welcome! Before running any labs, this guide gives you the **big picture** of our 3-day Azure playground: **what resources exist**, **who creates them**, **how they connect**, and **how all 5 members in each group work together**.

> **Browser Login Tip:** Always open the [Azure Portal](https://portal.azure.com) in a **new Incognito / InPrivate window** (`Ctrl+Shift+N`) and sign in with your assigned `userXX@attt21.onmicrosoft.com` account so personal or work sessions do not interfere.

---

## 1. The Big Picture (At a Glance)

We have **20 students** working in **4 groups of 5** (`Group 1` .. `Group 4`). Instead of every student building heavy infrastructure from scratch, the environment is split into three color-coded layers:

- 🔵 **Blue — Shared Foundation (Trainer-Prepared Once):** One shared network (`shared-vnet`), one **Azure Bastion** (`shared-bastion`, Standard SKU), one **Client Test VM** (`shared-probe`), and one **Linux Jenkins & Apache Guacamole VM** (`shared-jenkins` over port `80`).
- 🟢 **Green — Group & Student Foundation (Trainer-Prepared):** Each group gets its own Resource Group (`grp01-rg` .. `grp04-rg`) with its **IIS Target VM**, **App Service**, **Storage**, **SQL**, **Key Vault**, **Application Insights**, and **5 dedicated student Windows VMs (`user01-vm`–`user20-vm`)** across `eastus2` and `westus2`.
- 🟠 **Amber — Created by Students & Groups During Labs:** The NSGs, Practice VNets, DNS records, NSG rules, Key Vault secrets, SQL tables, and Terraform QA App Services that **you** create and configure during class.

```mermaid
flowchart TB
    classDef shared fill:#dbeafe,stroke:#1d4ed8,color:#1e3a8a,stroke-width:2px
    classDef grp fill:#dcfce7,stroke:#15803d,color:#14532d,stroke-width:2px
    classDef student fill:#fef3c7,stroke:#b45309,color:#78350f,stroke-width:2px

    subgraph S["🔵 Shared Foundation (shared-net-rg · Trainer)"]
        VNET["Azure Virtual Network<br/>shared-vnet (10.40.0.0/16)"]:::shared
        BAS["Azure Bastion<br/>shared-bastion (Browser HTTPS 443)"]:::shared
        PRB["Azure Virtual Machine (Client Test VM)<br/>shared-probe (10.40.2.4)"]:::shared
        JNK["Linux VM (Jenkins + Apache Guacamole)<br/>shared-jenkins (Port 80 / 10.40.2.5)"]:::shared
        DNS["Azure Private DNS Zone<br/>training.internal"]:::shared
    end

    subgraph G["🟢 Group 1..4 Foundation (grp01-rg .. grp04-rg · Trainer)"]
        IIS["Azure Virtual Machine (IIS Web Server)<br/>grp0X-iis (10.40.1X.4)"]:::grp
        UVM["Dedicated Student Windows VMs<br/>user01-vm..user20-vm (eastus2 / westus2)"]:::grp
        APP["Azure App Service (Linux .NET 10)<br/>grp0X-nd26-app (v1/v2/v3)"]:::grp
        ST["Azure Storage Account<br/>grp0Xnd26st"]:::grp
        SQL["Azure SQL Database<br/>grp0X-nd26-sql / orderdeskdb"]:::grp
        KV["Azure Key Vault<br/>grp0X-nd26-kv"]:::grp
        AI["Application Insights<br/>grp0X-ai"]:::grp
    end

    subgraph U["🟠 Created During Labs (Students & Group Active Leads)"]
        NSG["Network Security Group (NSG)<br/>grp0X-userXX-nsg (M01/M02)"]:::student
        PVN["Azure Virtual Network (Practice)<br/>grp0X-userXX-vnet (M02)"]:::student
        QA["Azure App Service (Terraform QA)<br/>grp0X-nd26-qa (M07)"]:::student
    end

    BAS -->|RDP over Private IP| PRB
    BAS -->|RDP over Private IP| IIS
    PRB -->|Test DNS & HTTP 80| IIS
    IIS -->|IMDS Token| ST
    APP -->|Managed Identity| ST
    APP -->|Managed Identity| SQL
    APP -->|Key Vault Ref| KV
    APP -->|Logs & Metrics| AI
    QA -->|Jenkins Deploy + Tests| AI
```

---

## 2. Clearing Up the VM Names (Bastion vs. Client Test VM vs. IIS Web Server VM)

It is easy to confuse the VM names at first, so here is the exact role of each machine:

| Name in Azure | Plain-English Role | Who Uses It? | When Is It Used? |
|---|---|---|---|
| **Azure Bastion** (`shared-bastion`) | **The secure doorway.** `Standard` SKU with IP-connect enabled inside `shared-vnet`; lets every student open `user01-vm`–`user20-vm` (across peered `eastus2-vnet` / `eastus-vnet` / `westus2-vnet`) and group VMs inside the Azure Portal browser over HTTPS (`443`)—no public IPs or open RDP port `3389` needed. | All 4 groups (`Reader` on `shared-net-rg` & `student-net-rg`) | Days 1–3 |
| **Shared VNet** (`shared-vnet`, `10.40.0.0/16`) | **The private highway.** Connects `AzureBastionSubnet`, the `probe` subnet (`shared-probe`), and all 4 group subnets (`grp01-subnet`–`grp04-subnet`) inside one private network so Bastion and `shared-probe` can reach every group's IIS VM over private IPs inside one unified VNet. | All 4 groups | Day 1 (`M02`–`M04`) |
| **Client Test VM** (`shared-probe`) | **The "client / tester" VM.** Lives in the `probe` subnet (`10.40.2.4`). Used from outside each group's subnet to test Private DNS resolution and whether NSG firewall rules allow or block traffic to `grp0X-iis`. *(Because Windows allows at most 2 concurrent RDP/Bastion sessions, the trainer runs it on the projector or 1 group Active Lead connects at a time; all groups can also check NSG rules anytime in **Azure Portal → Network Watcher → IP flow verify**.)* | Shared across class (1 VM total) | Day 1 (`M02`, `M04`) |
| **Group IIS Web Server VM** (`grp01-iis` .. `grp04-iis`) | **Your group's "web server" VM.** Lives in your group's subnet (`10.40.1X.4`). Hosts the legacy `.NET Framework 4.8` IIS website (`M04 Part B`) and tests how a VM uses Managed Identity (IMDS) to read a private Blob without passwords (`M03`). | 1 VM per group (`grp01`–`grp04`) | Day 1 (`M03`, `M04`) |
| **Dedicated Student Windows VM** (`user01-vm` .. `user20-vm`) | **Your personal Windows workstation.** `user01`–`user10` in `eastus2`, `user11`–`user20` in `westus2` (Bastion-only, `Standard_LRS` HDD). Run PowerShell, Playwright (`ui.py`), and browser checks independently. | 1 VM per student (`20` total) | Days 1–3 |
| **Linux Jenkins & Guacamole VM** (`shared-jenkins`) | **Browser-based CI/CD & Linux terminal host.** Serves **Jenkins** (`http://<ip>/`) and **Apache Guacamole** (`http://<ip>/guacamole/` with `user01`–`user20` logins) over port `80`, with `.NET 10`, `az`, `terraform`, and `python3`. | Shared (`20` individual Guacamole logins) | Days 2–3 (`M07`, `M08`) |

---

## 3. How `shared-vnet` Connects Components, VMs & Other VNets

All Day 1 VMs and Azure Bastion sit inside **one VNet (`shared-vnet`, `10.40.0.0/16`)** split into **6 non-overlapping subnets**, so Azure routes traffic between them automatically—**no VNet peering is needed**:

```mermaid
flowchart TB
    classDef shared fill:#dbeafe,stroke:#1d4ed8,color:#1e3a8a,stroke-width:2px
    classDef grp fill:#dcfce7,stroke:#15803d,color:#14532d,stroke-width:2px
    classDef student fill:#fef3c7,stroke:#b45309,color:#78350f,stroke-width:2px

    subgraph VNET["🔵 Azure Virtual Network: shared-vnet (10.40.0.0/16)"]
        S_BAS["Subnet: AzureBastionSubnet (10.40.250.0/26)<br/>Azure Bastion: shared-bastion"]:::shared
        S_PRB["Subnet: probe (10.40.2.0/24)<br/>Azure VM: shared-probe (10.40.2.4)"]:::shared
        S_G1["Subnet: grp01-subnet (10.40.11.0/24)<br/>Azure VM: grp01-iis (10.40.11.4)"]:::grp
        S_G2["Subnet: grp02-subnet (10.40.12.0/24)<br/>Azure VM: grp02-iis (10.40.12.4)"]:::grp
        S_G3["Subnet: grp03-subnet (10.40.13.0/24)<br/>Azure VM: grp03-iis (10.40.13.4)"]:::grp
        S_G4["Subnet: grp04-subnet (10.40.14.0/24)<br/>Azure VM: grp04-iis (10.40.14.4)"]:::grp
    end

    DNS["🔵 Azure Private DNS Zone: training.internal<br/>(Linked to shared-vnet via shared-link)"]:::shared
    PVN["🟠 Practice VNet: grp0X-userXX-vnet (10.50.0.0/16)<br/>(Intentionally isolated — NOT peered)"]:::student

    S_BAS -->|Private RDP 3389| S_PRB
    S_BAS -->|Private RDP 3389| S_G1
    S_BAS -->|Private RDP 3389| S_G2
    S_BAS -->|Private RDP 3389| S_G3
    S_BAS -->|Private RDP 3389| S_G4
    S_PRB -->|Same-VNet Routing + NSG| S_G1
    DNS -.->|Resolves names inside| VNET
```

- **Bastion ↔ VMs (`shared-vnet` + Cross-Subscription Peered VNets):** `shared-bastion` in `AzureBastionSubnet` reaches `shared-probe` and `grp01-iis`–`grp04-iis` inside `shared-vnet`, AND reaches `user01-vm`–`user20-vm` across Global VNet Peering to `eastus2-vnet` (`10.41.0.0/16`), `westus2-vnet` (`10.42.0.0/16`), and `eastus-vnet` (`10.43.0.0/16`) using private IPs only. Students only need **Reader** RBAC on `shared-net-rg` and `student-net-rg` plus their VM Resource Group (`grp0X-vms-rg`) to launch Bastion sessions in the Azure Portal.
- **Client Test VM ↔ IIS Web Server VMs:** `shared-probe` (`10.40.2.4`) reaches `grp01-iis`–`grp04-iis` (`10.40.11.4`–`10.40.14.4`) via built-in VNet routing, filtered by each group's NSG.
- **Private DNS ↔ `shared-vnet`:** `training.internal` is attached to `shared-vnet` via a **Virtual Network Link** (`shared-link`), so every VM in `shared-vnet` resolves `grp0X-iis.training.internal`.
- **Practice VNet (`grp0X-<user>-vnet`, `10.50.0.0/16`):** Intentionally **not** peered to `shared-vnet`—it is a standalone sandbox for practicing VNet/CIDR creation in `M02`.
- **PaaS Services (App Service, Storage, SQL, Key Vault, App Insights):** Use HTTPS endpoints and Managed Identity/RBAC over Azure's backbone rather than joining `shared-vnet`.

## 4. Network & Bastion Traffic Flow (Angle 1: Connectivity & Security)

```mermaid
flowchart LR
    classDef shared fill:#dbeafe,stroke:#1d4ed8,color:#1e3a8a,stroke-width:2px
    classDef grp fill:#dcfce7,stroke:#15803d,color:#14532d,stroke-width:2px
    classDef student fill:#fef3c7,stroke:#b45309,color:#78350f,stroke-width:2px

    BR["Student Browser<br/>(Azure Portal)"] -->|HTTPS 443| BAS["Azure Bastion<br/>shared-bastion (10.40.250.0/26)"]:::shared
    BAS -->|Private RDP 3389| PRB["Azure VM (Client Test VM)<br/>shared-probe (10.40.2.4)"]:::shared
    BAS -->|Private RDP 3389| IIS["Azure VM (IIS Web Server)<br/>grp0X-iis (10.40.1X.4)"]:::grp
    PRB -->|"1. Resolve-DnsName (training.internal)"| DNS["Azure Private DNS Record<br/>grp0X-iis -> 10.40.1X.4"]:::student
    PRB -->|"2. TCP / HTTP 80"| NSG["Network Security Group<br/>allow 200 / deny 100"]:::student
    NSG --> IIS
```

---

## 5. Day-by-Day Architecture Angles (What Changes & Why)

### Angle 2: Day 1 — Foundations, Networking, Identity & Dual Hosting (`M01`–`M04`)
```mermaid
flowchart LR
    classDef shared fill:#dbeafe,stroke:#1d4ed8,color:#1e3a8a,stroke-width:2px
    classDef grp fill:#dcfce7,stroke:#15803d,color:#14532d,stroke-width:2px
    classDef student fill:#fef3c7,stroke:#b45309,color:#78350f,stroke-width:2px

    U["Student (Portal + Cloud Shell)"] -->|M01: Create & Tag| NSG["Network Security Group<br/>grp0X-userXX-nsg"]:::student
    U -->|M02: Create Practice VNet| PVN["Azure Virtual Network<br/>grp0X-userXX-vnet"]:::student
    PRB["Azure VM (Client Test VM)<br/>shared-probe"]:::shared -->|M02: DNS + HTTP 80| IIS["Azure VM (IIS Web Server)<br/>grp0X-iis (Legacy IIS v1/v2)"]:::grp
    IIS -->|M03: IMDS Token| ST["Azure Storage Account<br/>grp0Xnd26st (identity-proof)"]:::grp
    U -->|M04: Deploy v1 -> v2 -> v1| APP["Azure App Service<br/>grp0X-nd26-app (.NET 10)"]:::grp
```

### Angle 3: Day 2 — Integrated Data, Secrets, Terraform & Jenkins (`M05`–`M08`)
```mermaid
flowchart LR
    classDef grp fill:#dcfce7,stroke:#15803d,color:#14532d,stroke-width:2px
    classDef student fill:#fef3c7,stroke:#b45309,color:#78350f,stroke-width:2px

    APP["Azure App Service<br/>grp0X-nd26-app (v3)"]:::grp -->|Managed Identity| SQL["Azure SQL Database<br/>orderdeskdb (01-migrate / 02-reset)"]:::student
    APP -->|Managed Identity| ST["Azure Storage Account<br/>grp0Xnd26st (proof.txt)"]:::student
    APP -->|Key Vault Ref| KV["Azure Key Vault Secret<br/>training-marker"]:::student
    TF["Terraform (M07)"]:::student -->|Provisions| QA["Azure App Service (QA)<br/>grp0X-nd26-qa"]:::student
    JK["Jenkins (M08)"]:::student -->|Build + Smoke Gate + Deploy| QA
```

### Angle 4: Day 3 — QA Testing, Monitoring & Release Gate (`M09`–`M12`)
```mermaid
flowchart LR
    classDef grp fill:#dcfce7,stroke:#15803d,color:#14532d,stroke-width:2px
    classDef student fill:#fef3c7,stroke:#b45309,color:#78350f,stroke-width:2px

    QA["Azure App Service (QA)<br/>grp0X-nd26-qa"]:::student -->|M09: API / UI / Load| TST["QA Test Scripts<br/>smoke.py · ui.py · load.py"]:::student
    QA -->|M10: Error & Delay Telemetry| AI["Application Insights<br/>grp0X-ai (KQL)"]:::grp
    QA -->|M11: Missing Blob 503 Test| ST["Azure Storage Account<br/>grp0Xnd26st"]:::grp
    AI -->|M12: Root Cause + Fix/Rollback| GO["Final Release Decision: GO / HOLD"]:::student
```

---

## 6. Why Are Foundation Resources Pre-Created? (Ownership Matrix)

Creating VMs, Bastion, App Service Plans, SQL Servers, and Log Analytics workspaces takes **15–25 minutes per resource** and requires subscription-level rights. Pre-creating the foundation lets your group spend **80% of class time** on practical configuration, deployment, automation, and troubleshooting.

| Layer | Resource | Pattern | Created By | Used In |
|---|---|---|---|---|
| 🔵 **Shared** | Shared RG, VNet, Bastion, Client Test VM, Private DNS | `shared-net-rg`, `shared-vnet`, `shared-bastion`, `shared-probe`, `training.internal` | Trainer (before class) | Day 1 |
| 🟢 **Group** | Group RG & Subnet | `grp01-rg`..`grp04-rg`, `grp0X-subnet` | Trainer (before class) | Days 1–3 |
| 🟢 **Group** | IIS Target VM | `grp01-iis`..`grp04-iis` | Trainer (before class) | Day 1 (`M03`, `M04`) |
| 🟢 **Group** | App Service, Storage, SQL, Key Vault, App Insights | `grp0X-nd26-app`, `grp0Xnd26st`, `grp0X-nd26-sql`, `grp0X-nd26-kv`, `grp0X-ai` | Trainer (before class) | Days 1–3 |
| 🟠 **Student** | Individual NSG & Practice VNet | `grp0X-<user>-nsg`, `grp0X-<user>-vnet` | **Each Student** | Day 1 (`M01`, `M02`) |
| 🟠 **Group** | QA Subnet, DNS record, NSG rules, SQL schema, KV secret, Terraform QA App | `grp0X-qa`, `grp0X-iis`, `training-marker`, `grp0X-nd26-qa` | **Group Active Lead** *(rotating member running shared writes)* | Days 1–3 |

---

## 7. Azure Regions by Group

- **Foundation (`centralindia`):** `shared-net-rg` and `grp01-rg`–`grp04-rg` are provisioned in `centralindia` so Bastion (`shared-bastion`) and the VMs communicate over `shared-vnet`.
- **Day 2 Terraform QA Environments (`M07`):** Each group's `learner.auto.tfvars` deploys its new QA App Service to its assigned region:
  - **Group 1 (`grp01-nd26-qa`):** `centralindia`
  - **Group 2 (`grp02-nd26-qa`):** `eastus`
  - **Group 3 (`grp03-nd26-qa`):** `southeastasia`
  - **Group 4 (`grp04-nd26-qa`):** `uksouth`

---

## 8. Keeping All 5 Group Members Engaged (`Member 1` – `Member 5`)

In every group, number yourselves **Member 1** through **Member 5** (e.g., in Group 1: `user01` = Member 1, ..., `user05` = Member 5):

```mermaid
flowchart LR
    M1["Active Lead (Rotates each module)<br/>Runs shared write/deploy commands"] --> M2["Portal Verifier<br/>Checks IAM, Tags, KV & Metrics"]
    M2 --> M3["Endpoint & Browser Tester<br/>Tests /health, /orders, /config & IIS"]
    M3 --> M4["QA & Log Analyst<br/>Runs smoke.py, load.py & KQL"]
    M4 --> M5["Evidence Scribe<br/>Captures PASS/FAIL & timestamps"]
```

- **M01:** Everyone creates their own NSG (`grp0X-<user>-nsg`)
- **M02:** **Member 1** drives shared DNS/NSG; everyone creates their own Practice VNet (`grp0X-<user>-vnet`)
- **M03:** **Member 2** drives IIS VM Managed Identity & IMDS check; everyone verifies Portal IAM (`Reader` vs `Contributor`)
- **M04:** **Member 3** drives App Service & IIS `v1` → `v2` → `v1`
- **M05–M06:** **Member 4** drives SQL/Blob/V3 & Key Vault
- **M07–M08:** **Member 5** drives Terraform QA & Jenkins CI/CD
- **M09–M12:** Rotate per experiment (`Error`, `Delay`, `Dependency`, `M12` assessment)
