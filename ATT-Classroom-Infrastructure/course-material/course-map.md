# Course Map

**Source Material Inspected:** Workspace root `README.md`, `day-01/README.md`, `day-02/README.md`, `day-03/README.md`, `shared/lab-matrix.md`, `_trainer-prep/TOC-coverage.csv`, `_trainer-prep/mcq-question-bank.csv`.

---

## 1. Course Overview

| Field | Details from Course Material |
| --- | --- |
| **Course Name** | Azure Practical Training |
| **Target Audience** | Developers & QA Engineers |
| **Duration** | 3 Days · 21 Hours (7 hours per day; 80% practical exercises / 20% technical concepts) |
| **Participant Grouping** | 20 accounts (`user01`–`user20`), organized into 4 groups of 5 (`grp01-rg`–`grp04-rg`) plus dedicated Windows VMs (`user01-vm`–`user20-vm`) |
| **Shared Classroom App** | **OrderDesk** (`v1` & `v2` on Day 1; `v3` data-driven on Day 2; QA/Monitoring on Day 3; legacy `.NET Framework 4.8` IIS app in `M04`) |

---

## 2. Daily Structure & Modules

| Day | Focus & App Release | Mandatory Modules |
| --- | --- | --- |
| **Day 1 (7h)** | Azure foundations & application deployment (`OrderDesk V1 & V2`) | `M01` Azure fundamentals (1h) · `M02` Networking (1.5h) · `M03` Identity & access (1.5h) · `M04` Application hosting (3h) |
| **Day 2 (7h)** | Data, configuration & deployment automation (`OrderDesk V3`) | `M05` Storage & databases (2h) · `M06` Configuration & secrets (1h) · `M07` Terraform (2h) · `M08` Jenkins CI/CD (2h) |
| **Day 3 (7h)** | Quality assurance, monitoring & resilience (`QA App Service`) | `M09` Azure testing & QA (2h) · `M10` Monitoring & troubleshooting (2h) · `M11` Security & resilience (1h) · `M12` End-to-end assessment (2h) |

---

## 3. Mapping Course Content to Mattermost Channels (`ATT`)

| Channel | Planned Content Mapping |
| --- | --- |
| `#announcements` | Welcome message, daily start/lunch schedules, official HTTPS/HTTP links, Active Lead rotation notice |
| `#classroom-discussion` | Daily check-ins, architecture reflections, cross-group observations |
| `#doubts-questions` | Lab errors, Incognito/Cloud Shell tips, Bastion/Guacamole clipboard troubleshooting, Q&A |
| `#learning-resources` | Links to GitHub `day-01/`, `day-02/`, `day-03/`, `shared/lab-matrix.md`, `architecture-guide.md`, and PDFs/slides |
| `#polls` | End-of-module knowledge checks (`M01`–`M12`) and daily readiness polls via `/poll` (Matterpoll `1.10.0`) |
| `#group-01` .. `#group-04` | Group-specific Active Lead handoff coordination and shared environment verification (`user01`–`05`, `06`–`10`, `11`–`15`, `16`–`20`) |
