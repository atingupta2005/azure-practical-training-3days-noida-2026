# Lab and Deliverable Map

**Source:** `day-01/README.md`, `day-02/README.md`, `day-03/README.md`, `shared/lab-matrix.md`, `shared/testing/`.

---

## 1. Execution Environments per Day

| Day | Modules | Active Environments & Tools | Group Env Files |
| --- | --- | --- | --- |
| **Day 1** | `M01`–`M04` | Azure Portal (Incognito), Cloud Shell (PowerShell), Azure Bastion (`userXX-vm`, `shared-probe`, `grp0X-iis`) | `shared/env/learner-day01.grp01.ps1` .. `.grp04.ps1` |
| **Day 2** | `M05`–`M08` | Azure Portal (`SQL`, `Blob`, `Key Vault`), Cloud Shell, Apache Guacamole (`/guacamole/`), Jenkins (`/`), Terraform | `shared/env/learner-days-2-and-3.grp01.ps1` .. `.grp04.ps1` |
| **Day 3** | `M09`–`M12` | Dedicated Windows VM via Bastion (`Playwright` `ui.py`), Cloud Shell, Application Insights KQL, Jenkins | Same Day 2/3 files with `$QaUrl` set post-`M07` |

---

## 2. Lab Deliverables & Shared Verification Scripts

| Day / Scope | Artefacts & Expected Evidence |
| --- | --- |
| **Day 1 (`M01`–`M04`)** | Personal NSG `grp0X-<user>-nsg` with `lab=day01` tag; NSG rule test (`Resolve-DnsName`, `Test-NetConnection`, `Invoke-WebRequest`); RBAC deny on `$DeniedRG` vs VM Managed Identity Blob read (`identity-ok`); `orderdesk-v1.zip` / `v2` / rollback `v1` on `grp0X-nd26-app` and `grp0X-iis` |
| **Day 2 (`M05`–`M08`)** | `proof.txt` in Storage (`grp0Xnd26st`); SQL `dbo.Orders` seeded (`01-migrate.sql`, `02-reset.sql`); `orderdesk-v3.zip` live; `TRAINING_MARKER` via Key Vault (`200` vs `503`); Terraform `grp0X-nd26-qa` provisioned; Jenkins SHA256 artifact + failed `FAIL_GATE=true` test |
| **Day 3 (`M09`–`M12`)** | `shared/testing/smoke.py`, `ui.py`, `load.py`, `order_contract.py`, `target_policy.py` pass against `$QaUrl`; `day-03/kql/queries.kql` diagnoses `Error`/`Delay`; security audit & `Dependency` recovery; Day 3 `reference/evidence.md` signed **GO/HOLD** |
