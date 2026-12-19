# Azure Naming Conventions

Consistent names make it easy to see **which group**, **which student**, and **which environment** owns every resource in the Azure Portal.

> **Azure Naming Rules to Keep in Mind:**
> - **Windows VM computer names:** Maximum **15 characters** (e.g., `grp01-iis`).
> - **Storage Accounts:** **3–24 lowercase letters and numbers only**—no hyphens (`grp01nd26st`).
> - **App Service, SQL Server & Key Vault:** Must be **globally unique** across all of Azure, so we include our class suffix **`nd26`**.

---

## 1. Shared & Group Resources (Pre-Prepared)

| Resource Type | Naming Pattern | Group 1 Example |
|---|---|---|
| **Shared Network RG** | `shared-net-rg` | `shared-net-rg` |
| **Shared VNet & Bastion** | `shared-vnet`, `shared-bastion` | `shared-vnet` (`10.40.0.0/16`) |
| **Shared Probe VM** | `shared-probe` | `shared-probe` (`10.40.2.4`) |
| **Private DNS Zone** | `training.internal` | Linked to `shared-vnet` |
| **Group Resource Group** | `grp0X-rg` | `grp01-rg`, `grp02-rg`, `grp03-rg`, `grp04-rg` |
| **Group Subnet** | `grp0X-subnet` | `grp01-subnet` (`10.40.11.0/24`) |
| **Group IIS Target VM** | `grp0X-iis` | `grp01-iis` |
| **Day 1 App Service Plan** | `grp0X-plan` | `grp01-plan` |
| **Day 1 App Service** | `grp0X-nd26-app` | `https://grp01-nd26-app.azurewebsites.net` |
| **Storage Account** | `grp0Xnd26st` | `grp01nd26st` |
| **Key Vault** | `grp0X-nd26-kv` | `grp01-nd26-kv` |
| **Azure SQL Server & DB** | `grp0X-nd26-sql` / `orderdeskdb` | `grp01-nd26-sql.database.windows.net` |
| **Log Analytics & App Insights** | `grp0X-law`, `grp0X-ai` | `grp01-ai` |

---

## 2. Student-Created Resources During Labs

Whenever you create a resource during the labs, include your **group** (`grp0X`) and **username** (`user01`–`user20`) so everyone can tell who created it:

| Module | Resource | Naming Pattern | Example (`user03` in Group 1) |
|---|---|---|---|
| **M01** | Network Security Group | `grp0X-<user>-nsg` | `grp01-user03-nsg` |
| **M02** | Practice VNet | `grp0X-<user>-vnet` | `grp01-user03-vnet` |
| **M02** | QA Subnet (in `shared-vnet`) | `grp0X-qa` | `grp01-qa` (`10.40.21.0/24`) |
| **M02** | Private DNS A-Record | `grp0X-iis` | `grp01-iis.training.internal` |
| **M07** | Terraform QA App Service | `grp0X-nd26-qa` | `https://grp01-nd26-qa.azurewebsites.net` |

---

## 3. Recommended Tags

Apply tags so resources stay organized:
- `purpose = training`
- `group = group-01` *(or `group-02` .. `group-04`)*
- `owner = user03` *(on resources you create individually)*
