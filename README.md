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

## 3. Detailed Training Content

### Day 1 — Foundations & Deployment

- **M01 · Azure fundamentals (1h)** — Resource groups, Portal, CLI and PowerShell; create resources and review costs.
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

> **Classroom Setup (Restricted Networks & Group Labs):** You will work in **groups of 5** (sharing one isolated group environment per team). You only need **VS Code** on your laptop and a **web browser** signed into the [Azure Portal](https://portal.azure.com). Run CLI, PowerShell, Terraform, and API checks directly in **Azure Cloud Shell (PowerShell)** inside the Azure Portal (no local installs needed), and connect to your group's Azure VM over HTTPS using **Azure Bastion** in the browser (no RDP port 3389 needed).

> **Delivery Note:** Azure access, sample applications, Windows VM, Terraform modules, Jenkins agents and test scripts are prepared before training. Advanced topics are introductory rather than mastery-level; all failure exercises use isolated non-production resources.
