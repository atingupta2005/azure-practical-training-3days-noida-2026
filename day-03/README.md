[Course Overview](../README.md) · [Day 1](../day-01/) · [Day 2](../day-02/) · [Day 3](../day-03/) · [Shared Tools](../shared/)

# Day 3 — QA, Monitoring and Release Readiness

**7 hours | 4 mandatory modules (`M09`–`M12`) | Use the Day 2 QA application only**

## Before We Begin

Yesterday we built our isolated QA environment with Terraform and automated our builds with Jenkins. Today, we put on our **QA and SRE hats**—we will run API, UI, and load tests against our QA app, investigate real errors and slowdowns using **Application Insights & KQL**, test what happens when a dependency breaks, and make a final **GO or HOLD** release decision.

### How we work today
- **Work together in your group of 5:** Your group shares one QA App Service (`$QaUrl`) and Application Insights workspace. Coordinate before running `Invoke-QAExperiment.ps1` (`Error`, `Delay`, or `Dependency`) so one teammate's fault experiment doesn't affect another teammate's `smoke.py` or `load.py` run.
- **Dedicated Windows VM (`user01-vm`–`user20-vm` via Bastion), Apache Guacamole (`http://20.219.142.167/guacamole/`), or Cloud Shell:**
  1. Open **Azure Cloud Shell (PowerShell)** (`>_` icon in the Azure Portal), your **Apache Guacamole** terminal (`user01`–`user20`), or your dedicated **Windows VM** (`user01-vm`–`user20-vm` via Bastion) and switch to `day-03/`.
     ```powershell
     cd ~/azure-practical-training-3days-noida-2026/day-03
     ```
  2. Load your Day 1 and Day 2 environment files (example `$QaUrl = "https://grp01-nd26-qa.azurewebsites.net"` for Group 1).
  3. Use **VS Code** (or `code` in Cloud Shell) to inspect KQL queries and test scripts.
- **Azure Portal (Incognito / InPrivate window):** Sign in to the [Azure Portal](https://portal.azure.com) in a **new Incognito / InPrivate window** (`Ctrl+Shift+N`) with your `userXX@attt21.onmicrosoft.com` account. Used in `M10` for Application Insights (Failures, Performance, and Logs/KQL) and in `M11` to review permissions and HTTPS settings.
- **Keep Day 1 untouched:** All Day 3 tests target your **Day 2 QA App Service (`$QaUrl`)** only.
- **Load your Day 2 variables and check baseline:**

```powershell
. ../shared/env/learner-day01.ps1
. ../shared/env/learner-day23.ps1
az account set --subscription $Subscription
if ($LASTEXITCODE -ne 0) { throw 'Cannot select assigned subscription; sign in with the approved tenant' }
../shared/env/Test-QATarget.ps1
python --version
if ($LASTEXITCODE -ne 0) { throw 'Python unavailable' }
python -c "import playwright; print('Playwright available')"
if ($LASTEXITCODE -ne 0) { throw 'Playwright unavailable; ask trainer' }
python ../shared/testing/smoke.py $QaUrl
if ($LASTEXITCODE -ne 0) { throw 'Baseline not ready; ask trainer for recovery' }
```

## Day 3 Checkpoints & Group Roles

| Module | Driver (runs experiments/fixes) | What the other 4 teammates do | What to verify | Reference |
|---|---|---|---|---|
| **M09** | **Member 1** (`load.py`) | Run `smoke.py`, check browser UI/endpoints, compare latency & RPS | `smoke.py`, `ui.py`, and 20-request `load.py` all pass with `errors=0` | [M09](#lab-m09) |
| **M10** | **Member 2** (`Error` / `Delay` script) | Query Application Insights Logs (`queries.kql`), track `operation_Id` & latency spike | Trigger `Error` (`503`) and `Delay` (`~1.2s`), trace with KQL, restore baseline | [M10](#lab-m10) |
| **M11** | **Member 3** (`Dependency` script) | Audit RBAC, HTTPS Only, and private Blob settings in Azure Portal | Verify RBAC/HTTPS exposure, trigger `Dependency` (`503`) fault, restore & pass smoke | [M11](#lab-m11) |
| **M12** | **Member 4 & 5** (Deploy & fix/rollback) | Run regression (`smoke.py` + `ui.py`), diagnose root cause in KQL/Portal, record **GO/HOLD** | End-to-end release, regression, diagnose injected defect, fix/rollback, final **GO/HOLD** | [M12](#lab-m12) |

See [expected outputs](reference/expected-outputs.md), [recovery guide](reference/recovery.md), [evidence sheet](reference/evidence.md), and [quick reference](reference/quick-reference.md) as needed.

---

<a id="lab-m09"></a>

## M09 — Azure Testing and QA (120 min)

![M09 Azure Testing and QA](assets/m09.png)

> **What each student does in M09:**
> - **Member 1 (Driver):** Run `smoke.py $QaUrl` and the bounded 20-request `load.py $QaUrl`.
> - **Member 2 & 3 (API & Browser Testers):** Check `$QaUrl`, `$QaUrl/health`, and `$QaUrl/api/orders` in browser and run `ui.py $QaUrl` (or observe via Bastion).
> - **Member 4 & 5 (Metrics & Evidence):** Record `errors=0`, `mean_ms`, `max_ms`, and `observed_rps` in `reference/evidence.md`.

Before we declare an app ready for users, checking `/health` is never enough—`/health` can say `ok` even while `/api/orders` or the web UI is broken! In this module, we run three layers of checks against our QA app: **API & integration**, **browser UI**, and a **short controlled load test**.

### 1. API and integration test (25 min)

> **Where you run this:** Azure Cloud Shell / your laptop (and you can also open `$QaUrl/health` and `$QaUrl/api/orders` in your browser)  
> **Who does this:** **Member 1 (Driver)** runs `smoke.py $QaUrl`; **All 5 members** test `$QaUrl/health` and `$QaUrl/api/orders` in their browser

```powershell
Invoke-RestMethod "$QaUrl/health"
Invoke-RestMethod "$QaUrl/api/orders"
python ../shared/testing/smoke.py $QaUrl
if ($LASTEXITCODE -ne 0) { throw 'Smoke failed; investigate before continuing' }
```

Expected output:
```text
status release
------ -------
ok     v3

value                                   Count
-----                                   -----
{@{id=101; status=Ready}, @{id=102...}}     2

PASS: smoke checks passed for https://grp01-nd26-qa.azurewebsites.net
```

`smoke.py` checks `/health`, release `v3`, exact order data (`101 Ready`, `102 Pending`), Key Vault config (`configured=true`), and Blob document content—all without printing any secret values.

![Module 09 Testing Outputs](assets/m09-testing-outputs.png)

> **Screenshot guide:** **1** `smoke.py` verifies `/health`, `/api/orders`, `/api/config`, and `/api/document` · **2** `ui.py` verifies Chromium navigation (`OrderDesk` → `View orders`) · **3** `load.py` runs 20 sequential requests with `0` errors.

### 2. Browser UI test (20 min)

> **Where you run this:** Your laptop (or Client Test VM via **Azure Bastion** if your laptop network blocks Playwright/Chromium or `*.azurewebsites.net`)  
> **Who does this:** **Member 2 & 3** run/observe `ui.py $QaUrl` and verify browser navigation; **Members 1, 4, 5** verify the HTML page and `/api/orders` in browser

```powershell
python ../shared/testing/ui.py $QaUrl
if ($LASTEXITCODE -ne 0) { throw 'Browser test failed; ask trainer' }
```

Playwright opens Chromium, checks the OrderDesk heading, clicks **View orders**, and verifies the order data renders properly. *(If your restricted network blocks installing Chromium, your trainer will demonstrate `ui.py` or you can run it from a prepared VM via Bastion.)*

### 3. Short controlled load test (27 min)

> **Where you run this:** **Azure Cloud Shell (PowerShell)**, **Apache Guacamole**, or your **Dedicated Windows VM (`user01-vm`–`user20-vm`)**  
> **Who does this:** **Member 1 (Driver)** runs `load.py $QaUrl` (one run per group); **Members 4 & 5** record latency, RPS, and `errors=0` in `reference/evidence.md`

```powershell
../shared/env/Test-QATarget.ps1
python ../shared/testing/load.py $QaUrl
if ($LASTEXITCODE -ne 0) { throw 'HOLD: load test failed; record, investigate and restore baseline before M10' }
```

This sends **20 sequential requests** (with a short pause between requests) and checks that every response is valid.

Sample live output from our validation environment:
```text
requests=20 errors=0 error_pct=0 mean_ms=237.5 max_ms=485.0 observed_rps=2.05
```

---

<a id="lab-m10"></a>

## M10 — Monitoring and Troubleshooting (120 min)

![M10 Monitoring and Troubleshooting](assets/m10.png)

> **What each student does in M10:**
> - **Member 2 (Driver):** Run `./scripts/Invoke-QAExperiment.ps1 -Scenario Error` and `-Scenario Delay` (one at a time).
> - **Member 1 & 3 (Portal Monitor):** Watch **Application Insights → Failures & Performance** in real time during the `503` and `1.2s` delay windows.
> - **Member 4 & 5 (KQL Analysts):** Run queries from `kql/queries.kql` in **Logs**, correlate `operation_Id`, and verify recovery with `smoke.py`.

When a user reports *"the app is failing"* or *"the app feels slow"*, guessing is slow and risky. In this module, we capture a healthy baseline in **Application Insights**, trigger two reversible experiments (`Error` and `Delay`), and then use **KQL (Kusto Query Language)** to find the exact failing operation and root cause.

### 1. Inspect the healthy baseline (15 min)

> **Where you run this:** Azure Portal (Application Insights)  
> **Who does this:** **All 5 members** (open `grp0X-ai` → **Failures** & **Performance** in Azure Portal)

1. In the **Azure Portal**, search for **Application Insights** and open your group's resource (`grp0X-ai`).
2. In the left menu, open **Investigate → Failures** and **Investigate → Performance**.
3. Set the **Time range** at the top to **Last 30 minutes** and note your normal request duration and `200` status codes so you have a baseline to compare against.

![Azure Portal Application Insights Failures](assets/portal-appinsights-failures.png)

> **Screenshot guide:** **1** Open **Investigate → Failures** · **2** Inspect the **Operations** tab for failing endpoints · **3** Click **View in Logs** to open KQL.

![Azure Portal Application Insights Performance](assets/portal-appinsights-performance.png)

> **Screenshot guide:** **1** Open **Investigate → Performance** · **2** Inspect **Operations** · **3** Compare **Avg / 50th / 95th / 99th** response times before and during the `Delay` experiment.

### 2. Run the error and slowness experiments (30 min)

> **Where you run this:** **Azure Cloud Shell (PowerShell)**, **Apache Guacamole**, or your **Dedicated Windows VM (`user01-vm`–`user20-vm`)**, inside `day-03/`  
> **Who does this:** **Member 2 (Driver)** runs `Invoke-QAExperiment.ps1`; **Members 1, 3, 4, 5** watch **Failures** and **Performance** update in Azure Portal

Our helper script `scripts/Invoke-QAExperiment.ps1` turns on a reversible flag, waits for the symptom to appear, and automatically restores the healthy setting in its `finally` block. Do not interrupt it mid-run.

```powershell
./scripts/Invoke-QAExperiment.ps1 -Scenario Error
./scripts/Invoke-QAExperiment.ps1 -Scenario Delay
```

Expected output:
```text
Experiment 'Error' active: /api/orders returned HTTP 503 while /health stayed 200; restored healthy settings.
Experiment 'Delay' active: observed ~1200ms response delay; restored healthy settings.
```

- **Error scenario:** `/api/orders` returns `503` while `/health` still returns `200` (`v3`).
- **Delay scenario:** Adds ~1.2 seconds of server delay so you can see the latency spike compared to your baseline.

![M10 Error and Delay Experiment Output](assets/m10-experiments-output.png)

### 3. Investigate with KQL (27 min)

> **Where you run this:** Azure Portal (Application Insights → Monitoring → Logs)  
> **Who does this:** **All 5 members** (run queries from `kql/queries.kql` in **Logs** and correlate `operation_Id`)

1. In your Application Insights resource (`grp0X-ai`), click **Monitoring → Logs** in the left menu (close the sample Queries hub popup if it appears).
2. Confirm the **Time range** **(1)** covers your experiment window, paste one query block at a time from [kql/queries.kql](kql/queries.kql) into the **KQL query editor** **(2)** (or [kql/workspace-queries.kql](kql/workspace-queries.kql) if querying the Log Analytics workspace directly), and click **Run** **(3)**.

![Azure Portal Application Insights Logs (KQL)](assets/portal-appinsights-logs.png)

> **Screenshot guide:** **1** Adjust **Time range** · **2** Paste your KQL query in the editor · **3** Click **Run**.
3. Find the failed `503` requests (`where success == false`) **(1)** and copy an `operation_Id` **(2)**.
4. Correlate that `operation_Id` with `exceptions` and `traces` **(3)** to see the exact cause (`System.InvalidOperationException: Training defect enabled`).

![Application Insights KQL Query Results](assets/m10-kql-results.png)

> **Screenshot guide:** **1** Query failed `503` requests · **2** Copy `operation_Id` from the result table · **3** Correlate in `exceptions` to pinpoint the root cause.
5. Compare average request duration before and during the `Delay` window.
6. *(If Azure log ingestion is delayed during class, use [reference/telemetry-fallback.md](reference/telemetry-fallback.md) and mark it as fallback.)*

Finally, confirm the QA app is completely healthy again:

```powershell
../shared/env/Test-QATarget.ps1
python ../shared/testing/smoke.py $QaUrl
if ($LASTEXITCODE -ne 0) { throw 'HOLD: monitoring experiment recovery not verified' }
```

Expected output:
```text
PASS: smoke checks passed for https://grp01-nd26-qa.azurewebsites.net
```

---

<a id="lab-m11"></a>

## M11 — Security and Resilience (60 min)

![M11 Security and Resilience](assets/m11.png)

> **What each student does in M11:**
> - **Member 3 (Driver):** Run `./scripts/Invoke-QAExperiment.ps1 -Scenario Dependency` and verify recovery.
> - **Member 1 & 2 (Security Auditors):** In Azure Portal, verify `HTTPS Only = On`, private Blob container, `Storage Blob Data Reader`, and `Key Vault Secrets User`.
> - **Member 4 & 5 (Endpoint & Evidence):** Confirm `/health` stays `200` while `/api/document` returns `503`, then record `smoke.py` recovery.

Now let's verify that our QA app follows **least-privilege security** and handles a broken dependency gracefully without crashing the entire process.

### 1. Review permissions and exposure (16 min)

> **Where you run this:** Azure Portal  
> **Who does this:** **All 5 members** (inspect Identity, HTTPS Only, private Blob, and Key Vault RBAC across your group's resources)

Inspect your group's QA App Service (`grp0X-nd26-qa`) and dependencies across these exact blades:
- **App Service (`grp0X-nd26-qa`):** **Settings → Identity** (**System assigned = On**) and **Settings → Configuration** **(1)** (**HTTPS Only = On** **(2)**, **Minimum TLS = 1.2** **(3)**).

![Azure Portal App Service Configuration HTTPS Only](assets/portal-appservice-https.png)

> **Screenshot guide:** **1** Open **Settings → Configuration** · **2** Confirm **HTTPS only** is checked · **3** Confirm **Minimum Inbound TLS Version = 1.2**.

- **Storage Account (`grp0Xnd26st`):** **Data storage → Containers** **(1)** (**Anonymous access level = Private** **(2)**) and **Access control (IAM)** (**`Storage Blob Data Reader`** assigned only to your app/VM identities).

![Azure Portal Storage Containers Private Access](assets/portal-storage-containers.png)

> **Screenshot guide:** **1** Open **Data storage → Containers** · **2** Confirm both `identity-proof` and `orders-docs` show **Anonymous access level = Private**.
- **Key Vault (`grp0X-nd26-kv`):** **Settings → Access configuration** (**Azure role-based access control**) and **Access control (IAM)** (**`Key Vault Secrets User`** assigned to your app).
- **Azure SQL (`orderdeskdb`):** Least-privilege database permissions (`SELECT` only for the app identity, never `db_owner`).

### 2. Simulate a dependency failure (20 min)

> **Where you run this:** **Azure Cloud Shell (PowerShell)**, **Apache Guacamole**, or your **Dedicated Windows VM (`user01-vm`–`user20-vm`)**, inside `day-03/`  
> **Who does this:** **Member 3 (Driver)** runs `Invoke-QAExperiment.ps1 -Scenario Dependency`; **All 5 members** check `/health` (`200`) vs `/api/document` (`503`) in browser and confirm recovery

```powershell
./scripts/Invoke-QAExperiment.ps1 -Scenario Dependency
```

Expected output:
```text
Experiment 'Dependency' active: /health returned 200 while /api/document returned 503; restored BLOB_URL and verified smoke.py PASS.
```

This temporarily points `BLOB_URL` to a missing file, confirms `/api/document` returns `503` while `/health` stays `200`, restores the real `BLOB_URL`, and verifies `smoke.py` passes again. Notice why checking `/health` alone is never enough to approve a release!

![M11 Dependency Fault and Recovery](assets/m11-dependency-fault.png)

---

<a id="lab-m12"></a>

## M12 — End-to-End Release Assessment (120 min)

![M12 End-to-End Assessment](assets/m12.png)
![Module 12 Release Assessment and GO/HOLD Flow](assets/m12-release-decision.png)

> **Screenshot guide:** **1** Deploy known-good release (`20` marks) · **2** Run `smoke.py` + `ui.py` regression (`20` marks) · **3** Triage injected defect via KQL/App Settings (`25` marks) · **4** Fix or roll back, re-verify, and record **GO / HOLD** (`35` marks).

> **What each student does in M12:**
> - **Member 4 & 5 (Release & Fix Drivers):** Trigger the Jenkins deploy, apply the approved fix or rollback after diagnosis, and restore settings.
> - **Member 1 & 2 (QA Regression):** Run initial and final `smoke.py`, `ui.py`, and browser checks on `$QaUrl`.
> - **Member 3 (Diagnostics & Decision Lead):** Inspect Application Insights KQL + App Settings to pinpoint the injected defect and lead the group's **GO / HOLD** sign-off.

Everything we practiced over the last 3 days comes together here. Your trainer will introduce an undisclosed, reversible defect into your group's QA environment **after** your initial regression passes. Coordinate inside your group of 5 (one **driver** runs the Jenkins deploy and fix/rollback while teammates inspect Application Insights, run `smoke.py`, and record evidence) to make an evidence-backed **GO** or **HOLD** decision.

| Step | Time | Marks | What to capture |
|---|---:|---:|---|
| 1. Deploy known-good release using your Jenkins job | 18 min | 20 | Build number, commit ID, and artifact SHA256 |
| 2. Run API, UI, and integration regression | 16 min | 20 | `smoke.py` and `ui.py` pass |
| 3. Investigate the injected defect | 22 min | 25 | Symptom, KQL/setting evidence, and root cause |
| 4. Fix or roll back as appropriate | 16 min | 20 | Restored setting/artifact and verification |
| 5. Final release readiness decision | 12 min | 15 | Full regression pass + **GO** or **HOLD** |

> **Remember:** Redeploying a ZIP does *not* reset App Settings—if a setting caused the fault, restore the setting as well. A passing release requires **both** clean regression tests and verified security/recovery evidence (passing score: 70/100; any critical safety or recovery failure is an automatic **HOLD**).

---

## End-of-Course Cleanup

Wait for your trainer's confirmation before deleting or deallocating any Azure resources. Record your final evidence in [reference/evidence.md](reference/evidence.md) without any passwords, tokens, or secrets.
