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

## 3. Prerequisites

- Basic understanding of cloud computing concepts:
  - IaaS, PaaS and SaaS
  - Cloud regions and availability zones
  - Virtual machines, storage and cloud databases
  - Scalability, elasticity and high availability
  - Cloud security and shared responsibility model
- Basic understanding of .NET applications, web applications and REST APIs.
- Familiarity with Windows operating systems and basic command-line operations.
- Basic understanding of networking concepts such as IP addresses, subnets, ports, DNS, HTTP/HTTPS, etc.
- Basic knowledge of SQL and relational databases.
- Familiarity with Git and source code management.
- Basic understanding of application development, deployment and testing processes.
- Basic understanding of authentication and authorization.
- Awareness of CI/CD concepts and Development, QA and Production environments.

## 4. Detailed Training Content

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

> **Delivery Note:** Azure access, sample applications, Windows VM, Terraform modules, Jenkins agents and test scripts are prepared before training. Advanced topics are introductory rather than mastery-level; all failure exercises use isolated non-production resources.
