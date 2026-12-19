# Detailed Lab Architecture, Ownership & Group Engagement Guide

This document explains **who creates each Azure resource**, **why it exists**, **when it is used (Days 1–3)**, **how traffic flows**, and **how all 5 members in each group stay engaged** in every module.

---

## 1. Why Are Some Resources Pre-Created?

Creating VMs, Azure Bastion, App Service Plans, SQL Servers, and Log Analytics workspaces from scratch takes **15–25 minutes per resource** and requires subscription-level permissions. To keep **80% of class time focused on real hands-on skills** (networking, security, deployments, Terraform, CI/CD, QA testing, and troubleshooting), the trainer pre-creates the heavy foundation before class, while **groups and individual students create and configure the targeted lab resources**.

---

## 2. Resource Ownership Matrix (Who Creates What, Why & When)

### A. Trainer-Created Shared Foundation (`shared-net-rg`)
| Resource | Name | Purpose (Why) | Used In |
|---|---|---|---|
| **Resource Group** | `shared-net-rg` | Holds the shared VNet, Bastion, Probe VM, and Private DNS | Day 1 |
| **Virtual Network** | `shared-vnet` (`10.40.0.0/16`) | Private cloud network connecting `probe` and all 4 group subnets | Day 1 (`M02`–`M04`) |
| **Azure Bastion** | `shared-bastion` | Browser-based HTTPS (`443`) access to all VMs without public IPs or open RDP (`3389`) | Day 1 (`M02`–`M04`) |
| **Probe VM** | `shared-probe` (`10.40.2.4`) | Acts as a client in a separate subnet to test Private DNS and NSG `Allow`/`Deny` rules | Day 1 (`M02`, `M04`) |
| **Private DNS Zone** | `training.internal` | Resolves internal names (`grp0X-iis.training.internal`) inside `shared-vnet` | Day 1 (`M02`, `M04`) |

### B. Trainer-Created Group Foundation (`grp01-rg` .. `grp04-rg`)
| Resource | Pattern | Purpose (Why) | Used In |
|---|---|---|---|
| **Group RG** | `grp01-rg` .. `grp04-rg` | Isolates each 5-student team (`Contributor` on own RG; `Reader` across subscription) | Days 1–3 |
| **IIS Target VM** | `grp01-iis` .. `grp04-iis` | Runs legacy `.NET Framework 4.8` on IIS and tests VM Managed Identity (IMDS) | Day 1 (`M03`, `M04`) |
| **App Service Plan & App** | `grp0X-plan`, `grp0X-nd26-app` | Hosts modern `.NET 10` OrderDesk (`v1`, `v2`, `v3`) | Days 1–2 (`M04`–`M06`) |
| **Storage Account** | `grp01nd26st` .. `grp04nd26st` | Stores `proof.txt` for Managed Identity (`M03`) and OrderDesk `v3` (`M05`) | Days 1–3 |
| **Azure SQL Server & DB** | `grp0X-nd26-sql` / `orderdeskdb` | Stores real `Orders` rows (`101 Ready`, `102 Pending`) | Days 2–3 (`M05`, `M09`, `M12`) |
| **Key Vault** | `grp01-nd26-kv` .. `grp04-nd26-kv` | Stores `training-marker` secret resolved by App Service Managed Identity | Days 2–3 (`M06`, `M09`, `M12`) |
| **App Insights & LAW** | `grp0X-ai`, `grp0X-law` | Captures requests, `503` errors, and latency for KQL investigation | Day 3 (`M10`, `M12`) |

### C. Group- & Student-Created Resources (During Class)
| Module | Created By | Resource | Pattern | Purpose (Why) |
|---|---|---|---|---|
| **M01** | **Each Student** | NSG + Tags | `grp0X-<user>-nsg` | Practice creating & tagging resources in Portal/CLI |
| **M02** | **Each Student** | Practice VNet | `grp0X-<user>-vnet` | Practice CIDR & subnet creation safely |
| **M02** | **Group Driver** | QA Subnet + DNS A-Record + NSG Rules | `grp0X-qa`, `grp0X-iis`, `allow/deny-probe-http` | Connect Private DNS and test NSG firewall allow/deny/recovery |
| **M05** | **Group Driver** | Blob upload & SQL tables | `proof.txt`, `dbo.Orders` | Seed database & document for OrderDesk `v3` |
| **M06** | **Group Driver** | Key Vault Secret & App Setting | `training-marker` | Link secret via Key Vault reference & test `503` recovery |
| **M07** | **Group Driver** | QA App Service & Plan (Terraform) | `grp0X-nd26-qa` | Provision isolated QA environment via IaC |

---

## 3. Region & Quota Strategy (Avoiding Subscription Limits)

- **VMs & Bastion (`centralindia`):** Azure Bastion connects to VMs in the same VNet (`shared-vnet` in `centralindia`). With 4 group IIS VMs + 1 Probe VM (`Standard_B2s`, 2 vCPUs each = 10 vCPUs total), we stay comfortably inside the 20-vCPU `centralindia` regional limit.
- **PaaS & Terraform QA Environments (1 Region per Group):** To prevent App Service Plan (`B1`) or SQL quota bottlenecks when all 4 groups deploy simultaneously, each group's PaaS/QA resources can target a dedicated region:
  - **Group 1 (`grp01-rg`):** `centralindia`
  - **Group 2 (`grp02-rg`):** `eastus`
  - **Group 3 (`grp03-rg`):** `southeastasia`
  - **Group 4 (`grp04-rg`):** `uksouth`

---

## 4. Network & Deployment Flow

```mermaid
flowchart LR
    P["Student Browser<br/>(Azure Portal + Cloud Shell)"] -->|HTTPS 443| B["Azure Bastion<br/>(shared-bastion)"]
    P -->|HTTPS 443| AS["App Service<br/>(grp0X-nd26-app / qa)"]
    B -->|Private RDP| PR["Probe VM<br/>(shared-probe: 10.40.2.4)"]
    B -->|Private RDP| IIS["Group IIS VM<br/>(grp0X-iis: 10.40.1X.4)"]
    PR -->|DNS: training.internal<br/>HTTP 80 via NSG| IIS
    IIS -->|IMDS 169.254.169.254| ST["Storage Account<br/>(grp0Xnd26st)"]
    AS -->|Managed Identity| SQL["Azure SQL<br/>(orderdeskdb)"]
    AS -->|Managed Identity| ST
    AS -->|Key Vault Ref| KV["Key Vault<br/>(grp0X-nd26-kv)"]
    AS -->|Telemetry| AI["App Insights<br/>(grp0X-ai)"]
```

---

## 5. Keeping All 5 Group Members Engaged (`Member 1` – `Member 5`)

In every group, number yourselves **Member 1** through **Member 5** (for example, in Group 1: `user01` = Member 1, `user02` = Member 2, ..., `user05` = Member 5):

| Role | What they do during each module |
|---|---|
| **Driver (Rotates each module)** | Runs the shared write action (`M02` DNS/NSG, `M04` deploy, `M05` SQL/deploy, `M06` KV, `M07` Terraform, `M08` Jenkins, `M10`/`M11` fault script, `M12` fix) |
| **Portal Verifier** | Watches the resource in Azure Portal (Tags, NSG effective rules, IAM, Key Vault green checkmark, App Insights Failures/Performance) |
| **Endpoint & Browser Tester** | Tests `/health`, `/api/orders`, `/api/document`, `/api/config`, and IIS pages in the browser and checks expected responses |
| **QA & Log Analyst** | Runs `smoke.py`, `load.py`, and KQL queries (`queries.kql`) and compares baseline vs. failure metrics |
| **Evidence Scribe** | Records actual PASS/FAIL outputs, timestamps, and screenshots into the group's `evidence.md` |

### Driver Rotation Schedule
- **M01:** Everyone creates their own NSG (`grp0X-<user>-nsg`)
- **M02:** **Member 1** drives shared DNS/NSG; everyone creates their own Practice VNet (`grp0X-<user>-vnet`)
- **M03:** **Member 2** drives IIS VM Managed Identity & IMDS check; everyone verifies Portal IAM (`Reader` vs `Contributor`)
- **M04:** **Member 3** drives App Service & IIS `v1` → `v2` → `v1`
- **M05–M06:** **Member 4** drives SQL/Blob/V3 & Key Vault
- **M07–M08:** **Member 5** drives Terraform QA & Jenkins CI/CD
- **M09–M12:** Rotate per experiment (`Error`, `Delay`, `Dependency`, `M12` assessment)
