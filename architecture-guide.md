# OrderDesk Application & Architecture Guide

Before jumping into the labs, this guide explains **what we are building**, **how the OrderDesk application works**, **which Azure architecture we use on each day (and why)**, and **the playground rules** for working in groups.

---

## 1. The Playground, Rules & Communication

- **4 Groups of 5 (`group-01` .. `group-04`):** Each group works inside its own isolated Resource Group (`grp01-rg` .. `grp04-rg`).
- **Visibility vs. Edit Rights:** Everyone has **read-only (`Reader`)** visibility across the subscription so you can see other groups' setups, but you only have **edit (`Contributor`)** rights inside your own group's Resource Group.
- **One Active Lead at a Time:** Because 5 teammates share one group environment, one teammate acts as the **Active Lead** for each lab step (the person running shared write/deploy actions like `az webapp deploy`, `terraform apply`, or Portal edits so teammates do not overwrite each other), while teammates verify outputs and run checks.
- **How We Connect (No Local Installs or Open RDP Needed):**
  - **Azure Portal & Cloud Shell:** Manage resources and run CLI/PowerShell/Terraform/Python commands right in your browser.
  - **VS Code:** Inspect and edit code, SQL, Terraform, Jenkins, and KQL files on your laptop.
  - **Azure Bastion (HTTPS `443`):** Connect to Windows VMs right inside the Azure Portal browser—no public IP on VMs and no RDP port `3389` required.

---

## 2. What OrderDesk Does (Application Details)

**OrderDesk** is a small order-tracking web application built in two flavors to mirror real enterprise teams:

1. **Modern OrderDesk (.NET 10 Web API)** — runs on **Azure App Service (Linux)** across 3 versions:
   - **`v1` (Day 1):** Returns static health (`{"status":"ok","release":"v1"}`), static orders (`101 Ready`, `102 Pending`), and a responsive Order Queue dashboard (`/` with search and filter).
   - **`v2` (Day 1):** Adds a **3-Tab QA Workspace** (Orders Queue + Export CSV, QA Order Validation Form, and One-Click API Contract Checker + `/api/orders/{id}` lookup returning `200` or `404`) while keeping `/health` (`release: "v2"`) and `/api/orders` contracts identical for upgrades and rollbacks.
   - **`v3` (Days 2 & 3):** Connects to **Azure SQL** (real orders), **Azure Blob Storage** (order proof document), **Azure Key Vault** (configuration marker), and **Application Insights** (logs & performance), adding a **Dependency SLA Inspector** and **QA Endpoint & Negative Runner**.
2. **Legacy OrderDesk (ASP.NET Framework 4.8)** — runs on **Windows Server + IIS** (`v1` and `v2`) so we practice managing classic Windows-hosted web apps alongside modern cloud apps.

### OrderDesk Endpoints (`v3`)
| Endpoint | What it checks / returns |
|---|---|
| `GET /` | 3-tab QA & SRE Console showing active release, dependency cards, SQL Orders filter/CSV export, Dependency SLA timings, and negative contract checks |
| `GET /health` | Process health (`{"status":"ok","release":"v3"}`) — proves the web process is running, not that databases work |
| `GET /api/orders` & `GET /api/orders/{id}` | Returns orders from Azure SQL (`101 Ready`, `102 Pending`) or `404` on unknown IDs (`/api/orders/999`); returns `503` if `LAB_DEFECT=true` or SQL fails |
| `GET /api/document` | Reads `proof.txt` from Azure Blob Storage via Managed Identity (`{"document":"orderdesk-document-ok"}`); returns `503` if Blob is unreachable |
| `GET /api/config` | Reads the `TRAINING_MARKER` app setting via a **Key Vault Reference** (`@Microsoft.KeyVault(...)`), returning HTTP `200` (`{"configured":true}`) when set or HTTP `503` (`{"configured":false}`) when deleted or unauthorized. *(Note: `TRAINING_MARKER` is a deliberately non-secret "configuration canary / readiness switch" stored in Key Vault so QA engineers can verify RBAC wiring and fail-closed `503` readiness without touching real passwords or billing keys.)* |

### Why QA Tabs Exist in `v2`/`v3` — and How Real End Users Never See Them (`ENABLE_QA_TOOLS`)
In `v2` and `v3`, OrderDesk includes built-in QA workspaces (**Create Test Order (QA)**, **API Contract Checker**, **Dependency SLA Inspector**, and **QA Endpoint & Negative Runner**) to help developers and testers inspect API contracts (`200` vs `404`), measure per-dependency latency (`ms`), and verify Key Vault/SQL/Blob wiring in class. **Anonymous production shoppers should never see internal QA tabs or diagnostic panels.** Real engineering teams keep QA tools hidden from end users using three patterns:
1. **Environment / Feature Flag Gating (`ENABLE_QA_TOOLS=false` in Production):** Both `Program.cs` builds check `cfg["ENABLE_QA_TOOLS"]`. Keeping it `true` (default in QA `grp0X-nd26-qa`) renders the QA tabs; setting `ENABLE_QA_TOOLS=false` in Production (or toggling a flag in **Azure App Configuration Feature Manager**) hides all QA banners and tabs completely, leaving real shoppers with only the clean **Orders Queue**.
2. **Isolated Non-Production Environments:** Internal test runners belong only on QA/Staging slots (`grp0X-nd26-qa`) behind private VNets or Entra ID authentication.
3. **External Test Harnesses:** Automated contract checks (`smoke.py`, **Playwright** `ui.py`, Postman, or **Azure Load Testing**) normally call JSON endpoints (`/health`, `/api/orders`) externally without exposing UI tabs to customers.

### Smoke Tests, Playwright, `FAIL_GATE` & Built-in Azure QA Tools
- **Smoke Test (`smoke.py`):** Named after hardware engineers powering on a board to check if "smoke comes out," a software smoke test runs fast automated checks across core endpoints (`/health`, `/api/orders`, `/api/config`, `/api/document`) right after every deployment before investing time in deep UI or load testing.
- **`FAIL_GATE` (`Jenkinsfile`):** A negative-control switch (`FAIL_GATE=true` passes `--force-fail` to `smoke.py` in Jenkins Stage 2) proving the pipeline genuinely halts and skips **Deploy QA** whenever automated tests fail.
- **Playwright (`ui.py`):** Microsoft's open-source browser automation framework that launches headless Chromium, clicks **View orders**, blocks unsafe cross-origin redirects, and asserts real rendered DOM + JSON responses.
- **Built-in Azure QA & Monitoring Services (Alongside Python Scripts):**
  - **App Service Health Check (`/health`):** Azure automatically probes `/health` across App Service workers and replaces unhealthy instances.
  - **Application Insights → Availability Tests:** Runs managed synthetic HTTP pings from global Azure regions every 5 minutes without custom scripts.
  - **Azure Load Testing & Microsoft Playwright Workspaces:** Enterprise cloud-hosted scale testing that executes load profiles and parallel Playwright runs directly from Azure.

---

## 3. Why We Have an IIS Web Server VM and a Client Test VM

| VM | Where it lives | Why we need it |
|---|---|---|
| **IIS Web Server VM** (`grp0X-iis`) | Your group's subnet (`10.40.1X.0/24`) | Hosts the legacy `.NET Framework 4.8` IIS site (`M04 Part B`) and lets us test **VM Managed Identity / IMDS** (`169.254.169.254`) in `M03` |
| **Client Test VM** (`shared-probe`) | `probe` subnet (`10.40.2.0/24`) | Acts as a separate "client/tester" machine inside the VNet (`M02` & `M04 Part B`) so we can test **Private DNS** (`Resolve-DnsName`) and **NSG Allow/Deny firewall rules** across subnets |

Both VMs have **no public IP addresses** and are accessed only through **Azure Bastion** in the Azure Portal.

---

## 4. Day-by-Day Architecture (What Changes & Why)

### Day 1 — Foundations & Dual Hosting (`M01`–`M04`)
- **Architecture:** Single VNet (`shared-vnet`, `10.40.0.0/16`) with `AzureBastionSubnet`, `probe` subnet, and per-group subnets + Private DNS (`training.internal`) + Linux App Service (`v1`/`v2`) + Windows IIS Target VM (`v1`/`v2`).
- **Why:** Before automating anything, we learn how Azure organizes resources (Resource Groups, Tags, RBAC), how private networking and NSG firewalls work inside a VNet, how Managed Identity removes stored passwords, and how **PaaS (App Service)** compares to **IaaS (Windows IIS VM)**.

### Day 2 — Integrated Data, Secrets & Automation (`M05`–`M08`)
- **Architecture:** OrderDesk `v3` on App Service connects to **Azure SQL**, **Azure Blob Storage**, and **Azure Key Vault** using **Managed Identity** (zero passwords in config). Then **Terraform** provisions a separate **QA App Service**, and **Jenkins** builds, tests, and enforces a quality gate before deploying to QA.
- **Why:** Real applications need persistent data, secure secrets, repeatable infrastructure (IaC), and automated CI/CD gates so broken builds never reach QA.

### Day 3 — QA, Monitoring & Release Readiness (`M09`–`M12`)
- **Architecture:** Automated **API (`smoke.py`), Browser UI (`ui.py`), and Load (`load.py`)** tests target the Day 2 QA App Service, while **Application Insights & KQL** capture requests, failures (`503`), and server latency.
- **Why:** A successful deployment (`200` on `/health`) does not guarantee a healthy release. We learn to verify business behavior, trace failures with KQL, test dependency resilience, and make an evidence-backed **GO or HOLD** decision.

### Architecture Progression (Days 1 → 3)

```mermaid
flowchart LR
    D1["Day 1: Foundations<br/>App Service v1/v2 + IIS VM + VNet/Bastion"] --> D2["Day 2: Data & Automation<br/>OrderDesk v3 + SQL/Blob/KV + Terraform + Jenkins"]
    D2 --> D3["Day 3: QA & Resilience<br/>smoke/ui/load + App Insights/KQL + GO/HOLD"]
```

For the full resource ownership matrix (who creates what, why, when, and group member rotation), see [Lab Architecture & Ownership Guide](lab-architecture.md).

---

## 5. Plain-English Glossary of Azure Terms

| Term | Plain-English Meaning |
|---|---|
| **Tenant** | Your organization's Microsoft Entra ID directory (who can sign in). |
| **Subscription** | The billing and quota boundary in Azure (`MSDN`). |
| **Resource Group (RG)** | A logical folder that holds related Azure resources (`grp01-rg`). |
| **VNet & Subnet** | Your private cloud network (`10.40.0.0/16`) divided into smaller IP ranges (`10.40.11.0/24`). |
| **NSG (Network Security Group)** | Firewall rules that allow or deny traffic by IP, port, and priority (lower number wins). |
| **Private DNS** | Translates internal names (like `grp01-iis.training.internal`) into private IPs inside your VNet. |
| **Azure Bastion** | Browser-based HTTPS (`443`) jump service in Azure Portal to reach VMs without opening RDP (`3389`) to the internet. |
| **RBAC** | Role-Based Access Control—who (`user01`) can do what (`Reader`, `Contributor`) on which scope (`grp01-rg`). |
| **Managed Identity & IMDS** | Gives an Azure VM or App Service its own Entra ID identity so it gets tokens from `169.254.169.254` without saving passwords. |
| **App Service** | Managed PaaS web hosting where Azure manages the OS and runtime (`DOTNETCORE:10.0`). |
| **Key Vault Reference** | Lets App Service read secrets from Key Vault automatically using its Managed Identity. |
| **Terraform** | Infrastructure-as-Code tool that plans (`terraform plan`) and builds Azure resources repeatably. |
| **Application Insights & KQL** | Collects app requests, errors, and traces so you can query them with Kusto Query Language (KQL). |
