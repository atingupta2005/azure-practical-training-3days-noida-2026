# Azure Naming Conventions

Consistent names make it easy to see **which group**, **which student**, and **which environment** owns every resource in the Azure Portal.

> **Azure Naming Rules:**
> - **Windows VM computer names:** Maximum **15 characters** (e.g., `grp01-iis`).
> - **Storage Accounts:** **3–24 lowercase letters and numbers only**—no hyphens (`grp01nd26st`).
> - **App Service, SQL Server & Key Vault:** Globally unique across Azure, so we include our class suffix **`nd26`**.

---

## 1. Shared Foundation (`shared-net-rg`, Created by Trainer)

| Resource | Name | Purpose |
|---|---|---|
| **Shared Network RG** | `shared-net-rg` | Holds shared VNet, Bastion, Client Test VM, and Private DNS |
| **Shared VNet** | `shared-vnet` (`10.40.0.0/16`) | Connects `probe`, `AzureBastionSubnet`, and `grp01`–`grp04` subnets (`centralindia`) |
| **Student VM VNets** | `eastus2-vnet` (`10.41.0.0/16`), `eastus-vnet` (`10.43.0.0/16`), `westus2-vnet` (`10.42.0.0/16`) | Globally peered to `shared-vnet` for `user01-vm`–`user20-vm` |
| **Azure Bastion** | `shared-bastion` (Standard) | Browser-based HTTPS (`443`) access to all VMs across all peered VNets |
| **Client Test VM** | `shared-probe` (`10.40.2.4`) | Cross-subnet connectivity & DNS test client |
| **Linux Jenkins & Guacamole VM** | `shared-jenkins` (`10.40.2.5`) | Hosts **Jenkins** (`/`), **Apache Guacamole** (`/guacamole/`, 20 student logins), `.NET 10`, `az`, `terraform` on port `80` |
| **Dedicated Student Windows VMs** | `user01-vm`–`user08-vm` (`eastus2`), `user09-vm`–`user10-vm` (`eastus`), `user11-vm`–`user20-vm` (`westus2`) | Individual Windows Server VMs (`Standard_LRS` HDD, Bastion-only) in `grp01-vms-rg`–`grp04-vms-rg` |
| **Private DNS Zone** | `training.internal` | Internal DNS zone linked to `shared-vnet` |

---

## 2. All 4 Group Environments (Created by Trainer)

| Resource Type | Group 1 (`user01`–`05`) | Group 2 (`user06`–`10`) | Group 3 (`user11`–`15`) | Group 4 (`user16`–`20`) |
|---|---|---|---|---|
| **Resource Group** | `grp01-rg` | `grp02-rg` | `grp03-rg` | `grp04-rg` |
| **Subnet (`shared-vnet`)** | `grp01-subnet` (`10.40.11.0/24`) | `grp02-subnet` (`10.40.12.0/24`) | `grp03-subnet` (`10.40.13.0/24`) | `grp04-subnet` (`10.40.14.0/24`) |
| **IIS Target VM** | `grp01-iis` | `grp02-iis` | `grp03-iis` | `grp04-iis` |
| **App Service Plan** | `grp01-plan` | `grp02-plan` | `grp03-plan` | `grp04-plan` |
| **App Service (Day 1/2)** | `grp01-nd26-app` | `grp02-nd26-app` | `grp03-nd26-app` | `grp04-nd26-app` |
| **Storage Account** | `grp01nd26st` | `grp02nd26st` | `grp03nd26st` | `grp04nd26st` |
| **Key Vault** | `grp01-nd26-kv` | `grp02-nd26-kv` | `grp03-nd26-kv` | `grp04-nd26-kv` |
| **Azure SQL Server** | `grp01-nd26-sql` | `grp02-nd26-sql` | `grp03-nd26-sql` | `grp04-nd26-sql` |
| **App Insights & LAW** | `grp01-ai` / `grp01-law` | `grp02-ai` / `grp02-law` | `grp03-ai` / `grp03-law` | `grp04-ai` / `grp04-law` |

---

## 3. Student- & Group-Created Resources (During Labs)

Every resource you create includes your **group (`grp0X`)** and **username (`user01`–`user20`)**:

| Module | Created By | Resource | Naming Pattern | Example (`user01` in Group 1) |
|---|---|---|---|---|
| **M01** | Individual Student | Network Security Group | `grp0X-<user>-nsg` | `grp01-user01-nsg` |
| **M02** | Individual Student | Practice VNet | `grp0X-<user>-vnet` | `grp01-user01-vnet` |
| **M02** | Group Active Lead | QA Subnet (in `shared-vnet`) | `grp0X-qa` | `grp01-qa` (`10.40.21.0/24`) |
| **M02** | Group Active Lead | Private DNS A-Record | `grp0X-iis` | `grp01-iis.training.internal` |
| **M07** | Group Active Lead | Terraform QA App Service | `grp0X-nd26-qa` | `https://grp01-nd26-qa.azurewebsites.net` |

---

## 4. Required Tags

- `purpose = training`
- `group = group-01` *(or `group-02` .. `group-04`)*
- `owner = user01` *(on resources you create individually)*
