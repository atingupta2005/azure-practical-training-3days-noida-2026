# Azure Practical Training

**Developers & QA Engineers | 3 Days · 21 Hours**

## 1. Training Objectives

Enable developers and QA engineers to deploy, configure, test and troubleshoot .NET applications on Microsoft Azure. The course targets **80% practical exercises and 20% technical concepts**, using a shared application and isolated training environments.

## 2. Training Structure

| Day | Focus | Duration | Lab Guide |
|---|---|---|---|
| **Day 1** | Azure foundations & application deployment | 7h | [day-01/](day-01/) |
| **Day 2** | Data, configuration & deployment automation | 7h | [day-02/](day-02/) |
| **Day 3** | Quality assurance, monitoring & resilience | 7h | [day-03/](day-03/) |

Shared environment helpers and test runners used across Days 2 and 3 are in [shared/](shared/).

## 3. Student & Group Assignments

Students work in **4 groups of 5**. Open a **new Incognito / InPrivate browser window** (`Ctrl+Shift+N` in Chrome/Edge) and sign in to the [Azure Portal](https://portal.azure.com) using your assigned `@attt21.onmicrosoft.com` account (your trainer provides your initial password in class). Using an Incognito/InPrivate window avoids conflicts with any personal or work Microsoft accounts already signed into your browser.

| Group | Assigned Accounts | Resource Group | Dedicated Student Windows VMs |
|---|---|---|---|
| **Group 1** | `user01` – `user05` (`user01@attt21.onmicrosoft.com` .. `user05@attt21.onmicrosoft.com`) | `grp01-rg` | `user01-vm` – `user05-vm` (`grp01-vms-rg`, `eastus2`) |
| **Group 2** | `user06` – `user10` (`user06@attt21.onmicrosoft.com` .. `user10@attt21.onmicrosoft.com`) | `grp02-rg` | `user06-vm` – `user10-vm` (`grp02-vms-rg`, `eastus2` / `eastus`) |
| **Group 3** | `user11` – `user15` (`user11@attt21.onmicrosoft.com` .. `user15@attt21.onmicrosoft.com`) | `grp03-rg` | `user11-vm` – `user15-vm` (`grp03-vms-rg`, `westus2`) |
| **Group 4** | `user16` – `user20` (`user16@attt21.onmicrosoft.com` .. `user20@attt21.onmicrosoft.com`) | `grp04-rg` | `user16-vm` – `user20-vm` (`grp04-vms-rg`, `westus2`) |

> **Start here before Day 1:** Read the [Lab Architecture & Ownership Guide](lab-architecture.md) (who creates what, why, network flow, and group member roles), the [Application & Architecture Guide](architecture-guide.md), and the [Naming Conventions](naming-conventions.md).

## 4. Detailed Training Content

### Day 1 — Foundations & Deployment

- **M01 · Azure fundamentals (1h)** — Resource groups, Portal, CLI and PowerShell; create resources and organize tags.
- **M02 · Networking (1.5h)** — VNet, subnets, NSG and DNS; configure access and diagnose connectivity.
- **M03 · Identity & access (1.5h)** — Entra ID, RBAC and managed identities; test authorized and denied access.
- **M04 · Application hosting (3h)** — Deploy a modern .NET API to App Service; deploy a .NET Framework 4.8 application to prepared Windows/IIS infrastructure; validate and roll back.

### Day 2 — Data & Automation

- **M05 · Storage & databases (2h)** — Azure Blob Storage and Azure SQL; upload files, run migrations and reset test data.
- **M06 · Configuration & secrets (1h)** — Key Vault and environment settings; validate secret access and missing configuration.
- **M07 · Terraform (2h)** — Use prepared modules to plan, provision and validate an isolated QA environment.
- **M08 · Jenkins CI/CD (2h)** — Adapt a prepared Jenkinsfile; build, test, deploy and enforce a QA quality gate.

### Day 3 — Testing & Troubleshooting

- **M09 · Azure testing & QA (2h)** — Run API, UI and integration tests; execute a short load test and review results.
- **M10 · Monitoring & troubleshooting (2h)** — Application Insights, Azure Monitor and KQL; investigate errors and slow requests.
- **M11 · Security & resilience (1h)** — Check permissions and exposure; simulate a dependency failure and verify recovery.
- **M12 · End-to-end assessment (2h)** — Deploy a release, run regression tests, diagnose an injected defect, fix or roll back, and validate release readiness.

> **Classroom Setup (Restricted Networks & Group Labs):** You will work in **groups of 5** (sharing one isolated group environment per team) and each student also has a **dedicated Windows VM (`user01-vm`–`user20-vm`)** accessible in the browser via **Azure Bastion** (HTTPS `443`, no public IP or RDP port `3389` needed). You only need a **web browser in an Incognito / InPrivate window** signed into the [Azure Portal](https://portal.azure.com). Run CLI, PowerShell, Terraform, and API checks directly in **Azure Cloud Shell (PowerShell)**, on your dedicated Windows VM via **Azure Bastion** *(use the left **`>>`** clipboard icon to paste commands)*, or in your personal **Apache Guacamole** Linux terminal (`http://20.219.142.167/guacamole/` over port `80`; press **`Ctrl+Alt+Shift`** to open its clipboard drawer) and **Jenkins** (`http://20.219.142.167/` over port `80`).

## 5. Course Visual Tour

Each day's guide (`day-01/README.md` — 53 screenshots, `day-02/README.md` — 24 screenshots, `day-03/README.md` — 19 screenshots) walks through every step with annotated Azure Portal captures and live outputs:

- **Day 1 (`M01`–`M04`):** Resource groups, NSG rules, Private DNS, Bastion, Managed Identity, and OrderDesk `v1`/`v2` on App Service & IIS.
- **Day 2 (`M05`–`M08`):** OrderDesk `v3` on Azure SQL + Blob + Key Vault, Terraform QA provisioning, Apache Guacamole, and Jenkins CI/CD quality gates.
- **Day 3 (`M09`–`M12`):** API/UI/load testing, Application Insights KQL correlation, RBAC/HTTPS security audits, and final **GO / HOLD** release assessment.

![OrderDesk V3 Live Dashboard](day-02/assets/orderdesk-v3-dashboard.png)

![Jenkins Live Stage View](day-02/assets/jenkins-stage-view-live.png)
