[Course Overview](../README.md) · [Day 1](../day-01/) · [Day 2](../day-02/) · [Day 3](../day-03/) · [Shared Tools](../shared/)

# Day 3 — QA, Monitoring and Release Readiness

**7 hours | 4 mandatory modules (`M09`–`M12`) | Use the Day 2 QA application only**

## Before We Begin

Yesterday we built our isolated QA environment with Terraform (`grp0X-nd26-qa`) and automated our builds with Jenkins. Today, we put on our **QA and SRE hats**—we will run API, UI, and load tests against our QA app, investigate real errors and slowdowns using **Application Insights & KQL**, audit security and dependency resilience, and make an evidence-backed **GO or HOLD** release decision.

### How we work today
- **Work together in your group of 5:** Your group shares one QA App Service (`$QaUrl`) and Application Insights workspace (`grp0X-ai`). Coordinate before running `Invoke-QAExperiment.ps1` (`Error`, `Delay`, or `Dependency`) so one teammate's fault experiment does not affect another teammate's `smoke.py` or `load.py` run.
- **Dedicated Windows VM (`user01-vm`–`user20-vm` via Bastion), Apache Guacamole (`https://azurelinuxvm.centralindia.cloudapp.azure.com/guacamole/`), or Cloud Shell:**
  1. Open **Azure Cloud Shell (PowerShell)** (`>_` icon in the Azure Portal), your **Apache Guacamole** terminal (`user01`–`user20`), or your dedicated **Windows VM** (`user01-vm`–`user20-vm` via Bastion).
  2. Switch to `day-03/`:
     ```powershell
     cd ~/azure-practical-training-3days-noida-2026/day-03
     ```
  3. Ensure your group's pre-filled files are copied to `../shared/env/learner-day01.ps1` and `learner-days-2-and-3.ps1` *(replace `grp01` with `grp01`–`grp04`)* with `$QaUrl` set to your Module 7 URL (`https://$QaApp.azurewebsites.net`). See [../shared/lab-matrix.md](../shared/lab-matrix.md) for the full student/VM/tool reference across Days 1–3.
  4. Use **VS Code** (or `code` in Cloud Shell) to inspect KQL queries (`kql/queries.kql`) and test scripts.
- **Azure Portal (Incognito / InPrivate window):** Sign in to the [Azure Portal](https://portal.azure.com) in a **new Incognito / InPrivate window** (`Ctrl+Shift+N`) with your `userXX@attt21.onmicrosoft.com` account. Used in `M10` for Application Insights (**Failures**, **Performance**, and **Logs/KQL**) and in `M11` to audit **HTTPS Only**, **Private Storage Containers**, **Storage IAM**, and **Key Vault RBAC**.
- **Keep Day 1 untouched:** All Day 3 tests target your **Day 2 QA App Service (`$QaUrl`)** only (`Test-QATarget.ps1` blocks accidental writes to Day 1).
- **Load your Day 2 variables and check baseline:**

```powershell
# If not already copied from Day 2 (replace grp01 with grp01..grp04):
if (!(Test-Path ../shared/env/learner-day01.ps1)) { Copy-Item ../shared/env/learner-day01.grp01.ps1 ../shared/env/learner-day01.ps1 }
if (!(Test-Path ../shared/env/learner-days-2-and-3.ps1)) { Copy-Item ../shared/env/learner-days-2-and-3.grp01.ps1 ../shared/env/learner-days-2-and-3.ps1 }
. ../shared/env/learner-day01.ps1
. ../shared/env/learner-days-2-and-3.ps1
if ($QaUrl -eq 'PENDING_AFTER_M07') { throw 'Set $QaUrl = https://grp0X-nd26-qa.azurewebsites.net inside ../shared/env/learner-days-2-and-3.ps1 first' }
az account set --subscription $Subscription
if ($LASTEXITCODE -ne 0) { throw 'Cannot select assigned subscription; sign in with the approved tenant' }
../shared/env/Test-QATarget.ps1
python --version
if ($LASTEXITCODE -ne 0) { throw 'Python unavailable' }
python ../shared/testing/smoke.py $QaUrl
if ($LASTEXITCODE -ne 0) { throw 'Baseline not ready; ask trainer for recovery' }
```

> **Where `ui.py` runs:** Browser Playwright automation (`ui.py`) requires Chromium—run `python -c "import playwright; print('Playwright available')"` and `python ../shared/testing/ui.py $QaUrl` on your **dedicated Windows VM (`user01-vm`–`user20-vm`)** or local workstation (if Cloud Shell lacks Chromium, run `ui.py` on your VM via Bastion).

![Day 3 Baseline Check](assets/m09-baseline-preflight.png)

> **Screenshot guide:** Confirm `Test-QATarget.ps1` passes, Playwright is available, and `smoke.py $QaUrl` prints `PASS health, version, orders, config, document` before starting `M09`.

## Day 3 Checkpoints & Group Roles

| Module | Active Lead (runs shared experiments/fixes) | What the other 4 teammates do | What to verify | Reference |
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
> - **Member 1 (Active Lead):** Run `smoke.py $QaUrl` and the bounded 20-request `load.py $QaUrl`.
> - **Member 2 & 3 (API & Browser Testers):** Check `$QaUrl` (all 3 QA console tabs including negative `/api/orders/999` → `404`), `$QaUrl/health`, `$QaUrl/api/orders`, `$QaUrl/api/config`, and `$QaUrl/api/document`, and run `ui.py $QaUrl` on your dedicated VM.
> - **Member 4 & 5 (Metrics & Evidence):** Record `errors=0`, `mean_ms`, `max_ms`, `observed_rps`, and SLA threshold checks in `reference/evidence.md`.

### Why `/health` alone is never enough
A common mistake in production releases is trusting a `/health` endpoint that only returns `200 OK` without checking dependencies. Imagine OrderDesk's web process starts cleanly (`/health` = `200 OK`), yet:
- The SQL connection string is broken (`/api/orders` returns `503`), **or**
- The Key Vault secret reference failed (`/api/config` returns `503`), **or**
- A JavaScript or HTML regression breaks the **View orders** button in the browser.

In `M09`, we build **three complementary layers of QA confidence**—plus see how **built-in Azure QA & monitoring features** reinforce them:
1. **API & Data Contract (`smoke.py` — Automated Smoke Test):** A **smoke test** checks critical application paths immediately after deployment before running deeper tests. `smoke.py` verifies HTTP status codes, exact JSON schema (`order_contract.py`), `release=v3`, Key Vault resolution, and Blob content, returning exit code `0` (`PASS`) or non-zero (`FAIL`).
2. **Real Browser UI (`ui.py` — Powered by Playwright):** **Playwright** is Microsoft's open-source browser automation framework (similar to Selenium/Cypress). `ui.py` launches real headless Chromium, enforces `target_policy.py` (rejecting unsafe redirects), asserts `<h1>OrderDesk</h1>` is visible, clicks **View orders**, and validates live order JSON.
3. **Bounded Sequential Load (`load.py`):** Sends 20 controlled requests, measures `mean_ms`, `max_ms`, and `observed_rps`, and rejects any release with non-zero errors.

### QA Features in OrderDesk V3 vs. Real End Users (`ENABLE_QA_TOOLS`)
OrderDesk `V3` includes **Dependency SLA Inspector** (Tab 2: times each dependency endpoint in milliseconds so testers spot slow SQL vs Blob vs Key Vault calls) and **QA Endpoint & Negative Runner** (Tab 3: tests valid routes and `GET /api/orders/999` → `404` negative contracts directly).
- **Will real Production end users see these QA tabs?** **No.** In `day-02/integrated-app/Program.cs`, those diagnostic tabs are controlled by **`ENABLE_QA_TOOLS`**. Leaving it unset or `true` in our QA App Service (`grp0X-nd26-qa`) enables them for QA; setting **`ENABLE_QA_TOOLS=false`** in Production (or via **Azure App Configuration Feature Flags**) removes all QA banners and tabs cleanly so shoppers only see **Live SQL Orders**.

### 1. API and integration test (35 min)

> **Where you run this:** Azure Cloud Shell / Guacamole / Dedicated Windows VM (and open `$QaUrl` in your browser)  
> **Who does this:** **Member 1 (Active Lead)** runs `smoke.py $QaUrl`; **All 5 members** test `$QaUrl` (including positive + negative `/api/orders/999` QA checks), `/health`, `/api/orders`, `/api/config`, and `/api/document` in their browser

**Why run PowerShell (`Invoke-RestMethod`) and `smoke.py` when we already checked the browser UI?**
- **Browser UI (`$QaUrl/`):** Confirms visual layout for human testers, but clicking buttons in Chrome cannot assert strict JSON field types across environments or exit non-zero inside a Jenkins pipeline.
- **`Invoke-RestMethod`:** Prints formatted endpoint HTTP responses interactively in your terminal when debugging a broken dependency.
- **`smoke.py`:** Automates all 4 contract checks (`order_contract.py` + `target_policy.py`) in seconds and returns exit code `0`/`1` (`throw` on failure) so automated release gates block defective builds.

1. Open your group's QA URL in a browser tab (for example, Group 1: `https://grp01-nd26-qa.azurewebsites.net`) and inspect the **OrderDesk V3 QA & SRE Console**:
   - **Tab 1 (`1. Live SQL Orders`):** Confirm green status cards (`Service Health`, `Key Vault Config`, `Blob Document`) and orders `#101` (`Ready`) and `#102` (`Pending`). Try filtering and **Export CSV**.
   - **Tab 2 (`2. Dependency SLA Inspector`):** Inspect live HTTP status codes and per-dependency millisecond timings across SQL, Key Vault, and Blob Storage.
   - **Tab 3 (`3. QA Endpoint & Negative Runner`):** Click **Negative: GET /api/orders/999 (404)** and confirm clean `HTTP 404` error handling alongside `200 OK` checks.
2. Run the direct endpoint checks and `smoke.py`:
   ```powershell
   Invoke-RestMethod "$QaUrl/health"
   Invoke-RestMethod "$QaUrl/api/orders"
   Invoke-RestMethod "$QaUrl/api/config"
   Invoke-RestMethod "$QaUrl/api/document"
   python ../shared/testing/smoke.py $QaUrl
   if ($LASTEXITCODE -ne 0) { throw 'Smoke failed; investigate before continuing' }
   ```
3. Confirm the output matches below (note that `/api/config` returns `configured=True` without exposing the secret value):
   ```text
   status release
   ------ -------
   ok     v3

   id  status
   --  ------
   101 Ready
   102 Pending

   configured
   ----------
         True

   document
   --------
   orderdesk-document-ok

   PASS health, version, orders, config, document
   ```

![Module 09 Testing Outputs](assets/m09-testing-outputs.png)

> **Screenshot guide:** **1** `smoke.py` verifies `/health`, `/api/orders`, `/api/config`, and `/api/document` · **2** `ui.py` verifies Chromium navigation (`OrderDesk` → `View orders`) · **3** `load.py` runs 20 sequential requests with `0` errors.

### 2. Browser UI test (35 min)

> **Where you run this:** Your Dedicated Windows VM (`user01-vm`–`user20-vm` via Bastion) or your laptop if Playwright/Chromium is installed  
> **Who does this:** **Member 2 & 3** run/observe `ui.py $QaUrl`; **Members 1, 4, 5** verify the rendered OrderDesk dashboard and click **View orders** in their browser

1. Run the automated Playwright check:
   ```powershell
   python ../shared/testing/ui.py $QaUrl
   if ($LASTEXITCODE -ne 0) { throw 'Browser test failed; ask trainer' }
   ```
2. Observe what `ui.py` verifies:
   - Blocks service workers and any cross-origin or `3xx` redirects (`same_origin` policy).
   - Loads `$QaUrl` and asserts `<h1>` equals `OrderDesk`.
   - Clicks the **View orders** link and confirms `/api/orders` returns `HTTP 200` with valid `101 Ready` and `102 Pending` rows.
   - Prints `PASS browser navigation and order data`.

![Module 09 Browser UI Verification](assets/m09-ui-browser-check.png)

> **Screenshot guide:** `ui.py` validates origin safety, `<h1>OrderDesk</h1>`, the **View orders** click-through, and the `/api/orders` JSON contract.

### 3. Short controlled load test (50 min)

> **Where you run this:** Azure Cloud Shell (PowerShell) / Apache Guacamole / Dedicated Windows VM  
> **Who does this:** **Member 1 (Active Lead)** runs `load.py $QaUrl` (one run per group); **Members 4 & 5** record `mean_ms`, `max_ms`, and `observed_rps` in `reference/evidence.md`

1. Verify you are targeting QA (never Day 1), then run `load.py`:
   ```powershell
   ../shared/env/Test-QATarget.ps1
   python ../shared/testing/load.py $QaUrl
   if ($LASTEXITCODE -ne 0) { throw 'HOLD: load test failed; record, investigate and restore baseline before M10' }
   ```
2. Sample live output:
   ```text
   requests=20 errors=0 error_pct=0 mean_ms=237.5 max_ms=485.0 observed_rps=2.05
   ```
3. Evaluate against **production-grade QA release gates (SLOs)**:
   - **Availability SLO:** `errors` must be **`0`** (`error_pct = 0%`). Any `5xx` fails the release.
   - **Latency SLO:** Healthy `mean_ms` should stay below **`500 ms`** on `B1` (`max_ms < 1000 ms`)—compare this baseline against the `1200 ms` delay fault you test in `M10`!

### Built-in Azure QA & Testing Services (Beyond Scripts)
Python scripts (`smoke.py`, `ui.py`, `load.py`) run great inside CI/CD pipelines, while Azure also provides **managed cloud QA capabilities** out of the box:
1. **App Service Health Check (`grp0X-nd26-qa` → `Monitoring → Health check`):** Enable Health check pointing to `/health` so Azure automatically pings every instance every minute and removes unhealthy workers from routing.
2. **Application Insights Availability Tests (`grp0X-ai` → `Investigate → Availability`):** Creates synthetic HTTP URL ping / multi-step web tests from global Azure locations with zero local scripts, feeding SLA uptime percentages directly into Azure Monitor Alerts.
3. **Azure Load Testing & Microsoft Playwright Workspaces:** Managed cloud services that scale JMeter/Locust load scenarios (`load.py` at thousands of virtual users) and parallelize Playwright UI tests (`ui.py`) natively inside Azure with unified telemetry charts.

---

<a id="lab-m10"></a>

## M10 — Monitoring and Troubleshooting (120 min)

![M10 Monitoring and Troubleshooting](assets/m10.png)

> **What each student does in M10:**
> - **Member 2 (Active Lead):** Run `./scripts/Invoke-QAExperiment.ps1 -Scenario Error` and `-Scenario Delay` (one at a time).
> - **Member 1 & 3 (Portal Monitor):** Watch **Application Insights → Failures & Performance** in real time during the `503` and `1.2s` delay windows.
> - **Member 4 & 5 (KQL Analysts):** Run all 4 queries from `kql/queries.kql` in **Logs**, correlate `operation_Id`, and verify recovery with `smoke.py`.

When a user reports *"the app is failing"* or *"the app feels slow"*, guessing wastes time. **Application Insights** automatically collects every HTTP request (`requests`), unhandled or tracked error (`exceptions`), and application log (`traces`), linking them together with a shared **`operation_Id`**.

### 1. Inspect the healthy baseline (20 min)

> **Where you run this:** Azure Portal (Application Insights)  
> **Who does this:** **All 5 members** (open `grp0X-ai` → **Failures** & **Performance** in Azure Portal)

1. In the **Azure Portal**, search for **Application Insights** and open your group's resource (`grp0X-ai`, e.g., `grp01-ai`).
2. In the left menu, click **Investigate → Failures** **(1)**, check the **Operations** tab **(2)**, and note **View in Logs** **(3)**.
3. Set the **Time range** to **Last 30 minutes** and confirm failed request count is `0` (or baseline).

![Azure Portal Application Insights Failures](assets/portal-appinsights-failures.png)

> **Screenshot guide:** **1** Open **Investigate → Failures** · **2** Inspect the **Operations** tab for failing endpoints · **3** Click **View in Logs** to open KQL.

4. Next, click **Investigate → Performance** **(1)**, check **Operations** **(2)**, and record your healthy **Avg / 50th / 95th / 99th** durations **(3)** from `M09`.

![Azure Portal Application Insights Performance](assets/portal-appinsights-performance.png)

> **Screenshot guide:** **1** Open **Investigate → Performance** · **2** Inspect **Operations** · **3** Compare **Avg / 50th / 95th / 99th** response times before and during the `Delay` experiment.

### 2. Run the error and slowness experiments (40 min)

> **Where you run this:** Azure Cloud Shell (PowerShell) / Apache Guacamole / Dedicated Windows VM, inside `day-03/`  
> **Who does this:** **Member 2 (Active Lead)** runs `Invoke-QAExperiment.ps1`; **Members 1, 3, 4, 5** watch **Failures** and **Performance** update in Azure Portal and open `$QaUrl/api/orders` in browser during each window

Our helper script `scripts/Invoke-QAExperiment.ps1` turns on a reversible flag (`LAB_DEFECT=true` or `LAB_DELAY=true`), sends test requests so telemetry appears in Application Insights, and automatically restores the healthy setting in its `finally` block. Do not interrupt it mid-run.

1. Run the **Error** experiment first:
   ```powershell
   ./scripts/Invoke-QAExperiment.ps1 -Scenario Error
   ```
   - While it runs, notice `/api/orders` returns **`HTTP 503`** while `/health` still returns **`HTTP 200`**.
2. Next, run the **Delay** experiment:
   ```powershell
   ./scripts/Invoke-QAExperiment.ps1 -Scenario Delay
   ```
   - Notice `OrderDesk` adds `~1200 ms` of server delay on `/api/orders` while `/health` stays fast.
3. Expected output:
   ```text
   Experiment 'Error' active: /api/orders returned HTTP 503 while /health stayed 200; restored healthy settings.
   Experiment 'Delay' active: observed ~1200ms response delay; restored healthy settings.
   ```

![M10 Error and Delay Experiment Output](assets/m10-experiments-output.png)

> **Screenshot guide:** Both `Error` (`503` on `/api/orders`) and `Delay` (`~1200 ms`) automatically restore healthy App Settings and pass `smoke.py`.

### 3. Investigate with KQL (40 min)

> **Where you run this:** Azure Portal (Application Insights → Monitoring → Logs)  
> **Who does this:** **All 5 members** (run each query block from `kql/queries.kql` in **Logs** and correlate `operation_Id`)

1. In your Application Insights resource (`grp0X-ai`), click **Monitoring → Logs** in the left menu (close the Queries hub popup if it appears).
2. Set **Time range** **(1)** to **Last 30 minutes**, paste one query at a time into the **KQL query editor** **(2)**, and click **Run** **(3)**.

![Azure Portal Application Insights Logs (KQL)](assets/portal-appinsights-logs.png)

> **Screenshot guide:** **1** Adjust **Time range** · **2** Paste your KQL query in the editor · **3** Click **Run**.

3. Run **each** of the 4 queries from [kql/queries.kql](kql/queries.kql) (or [kql/workspace-queries.kql](kql/workspace-queries.kql) if querying the Log Analytics workspace directly):
   - **Query 1 — Recent requests timeline:**
     ```kusto
     requests
     | where timestamp > ago(30m)
     | project timestamp, name, resultCode, success, duration, operation_Id
     | order by timestamp desc
     ```
   - **Query 2 — Isolate failed `503` requests and copy `operation_Id`:**
     ```kusto
     requests
     | where timestamp > ago(30m)
     | where success == false
     | project timestamp, name, resultCode, operation_Id
     ```
   - **Query 3 — Compare average and P95 latency per endpoint (`Delay` proof):**
     ```kusto
     requests
     | where timestamp > ago(30m)
     | summarize count(), avg(duration), percentile(duration,95) by name
     ```
   - **Query 4 — Correlate the exact exception using `operation_Id`:**
     ```kusto
     exceptions
     | where timestamp > ago(30m)
     | project timestamp, type, outerMessage, operation_Id
     ```

![Application Insights KQL Query Results](assets/m10-kql-results.png)

![M10 KQL Correlation Output](assets/m10-kql-query-examples.png)

> **Screenshot guide:** **1** Query failed `503` requests (`Query 2`) · **2** Copy `operation_Id` from the result table · **3** Correlate in `exceptions` (`Query 4`) to confirm `System.InvalidOperationException: Training defect enabled`.

4. *(If Azure log ingestion is delayed during class, use [reference/telemetry-fallback.md](reference/telemetry-fallback.md) and mark it as fallback.)*
5. Finally, confirm the QA app is completely healthy again (20 min):
   ```powershell
   ../shared/env/Test-QATarget.ps1
   python ../shared/testing/smoke.py $QaUrl
   if ($LASTEXITCODE -ne 0) { throw 'HOLD: monitoring experiment recovery not verified' }
   ```
   Expected output:
   ```text
   PASS health, version, orders, config, document
   ```

> **Bonus Concept — Proactive Azure Monitor Alerts:** In production, you do not wait for users to report a `503` or `1200 ms` slowdown. Teams turn the KQL queries from Step 3 into **Azure Monitor Alert Rules** (for example: trigger an **Action Group** email/Teams/webhook whenever `Http5xx > 0` or `P95 response time > 1000 ms` for 5 minutes).

---

<a id="lab-m11"></a>

## M11 — Security and Resilience (60 min)

![M11 Security and Resilience](assets/m11.png)

> **What each student does in M11:**
> - **Member 3 (Active Lead):** Run `./scripts/Invoke-QAExperiment.ps1 -Scenario Dependency` and verify recovery.
> - **Member 1 & 2 (Security Auditors):** In Azure Portal, verify `HTTPS Only = On`, private Blob container, `Storage Blob Data Reader`, and `Key Vault Secrets User`.
> - **Member 4 & 5 (Endpoint & Evidence):** Confirm `/health` stays `200` while `/api/document` returns `503`, then record `smoke.py` recovery.

Security and resilience belong together: **least-privilege RBAC + HTTPS/TLS** prevent unauthorized access, while **graceful dependency handling** ensures one broken external service does not crash the entire web process.

### 1. Review permissions and exposure (30 min)

> **Where you run this:** Azure Portal  
> **Who does this:** **All 5 members** (audit Identity, HTTPS Only, Private Blob containers, Storage IAM, and Key Vault RBAC across your group's resources)

Inspect your group's QA App Service (`grp0X-nd26-qa`) and dependencies across these 4 security layers:

1. **App Service (`grp0X-nd26-qa`):**
   - Open **Settings → Identity** and confirm **System assigned = On**.
   - Open **Settings → Configuration** **(1)**, confirm **HTTPS only** is checked **(2)**, and confirm **Minimum Inbound TLS Version = `1.2`** **(3)**.

![Azure Portal App Service Configuration HTTPS Only](assets/portal-appservice-https.png)

> **Screenshot guide:** **1** Open **Settings → Configuration** · **2** Confirm **HTTPS only** is checked · **3** Confirm **Minimum Inbound TLS Version = 1.2**.

2. **Storage Account (`grp0Xnd26st`):**
   - Open **Data storage → Containers** **(1)** and confirm both `identity-proof` and `orders-docs` show **Anonymous access level = `Private`** **(2)**.
   - Open **Access control (IAM) → Role assignments** and confirm **`Storage Blob Data Reader`** is granted only to your group's VM and App Service Managed Identities (no shared account keys in App Settings).

![Azure Portal Storage Containers Private Access](assets/portal-storage-containers.png)

> **Screenshot guide:** **1** Open **Data storage → Containers** · **2** Confirm both `identity-proof` and `orders-docs` show **Anonymous access level = Private**.

![Azure Portal Storage Account IAM Role Assignments](assets/portal-storage-iam.png)

> **Screenshot guide:** **1** Open **Access Control (IAM)** · **2** Click **Role assignments** · **3** Confirm `Storage Blob Data Reader` is assigned only to Managed Identities (`grp0X-iis` / `grp0X-nd26-qa`).

3. **Key Vault (`grp0X-nd26-kv`):**
   - Open **Settings → Access configuration** and confirm **Azure role-based access control** is enabled.
   - Open **Access control (IAM)** and confirm **`Key Vault Secrets User`** is assigned to your App Service Managed Identity.
4. **Azure SQL (`orderdeskdb`):**
   - Least-privilege database permissions (`db_datareader` / `db_datawriter` for the app identity—never `db_owner` or `sqladmin` in `SQL_CONNECTION`).

### 2. Simulate a dependency failure (30 min)

> **Where you run this:** Azure Cloud Shell (PowerShell) / Apache Guacamole / Dedicated Windows VM, inside `day-03/`  
> **Who does this:** **Member 3 (Active Lead)** runs `Invoke-QAExperiment.ps1 -Scenario Dependency`; **All 5 members** check `$QaUrl/health` (`200`) vs `$QaUrl/api/document` (`503`) in browser and confirm recovery

1. Run the dependency fault experiment:
   ```powershell
   ./scripts/Invoke-QAExperiment.ps1 -Scenario Dependency
   ```
2. Observe what happens during the experiment:
   - `BLOB_URL` temporarily points to a missing blob (`missing-proof.txt`).
   - `/health` continues returning **`HTTP 200`** (the app process stays alive).
   - `/api/document` returns **`HTTP 503`** (graceful failure, no unhandled crash or secret leak).
   - The script automatically restores the real `BLOB_URL` and verifies `smoke.py` passes again.
3. Expected output:
   ```text
   Experiment 'Dependency' active: /health returned 200 while /api/document returned 503; restored BLOB_URL and verified smoke.py PASS.
   ```

![M11 Dependency Fault and Recovery](assets/m11-dependency-fault.png)

> **Screenshot guide:** `/health` stays `HTTP 200` while `/api/document` returns `HTTP 503`; once `BLOB_URL` is restored, `smoke.py` passes.

---

<a id="lab-m12"></a>

## M12 — End-to-End Release Assessment (120 min)

![M12 End-to-End Assessment](assets/m12.png)
![Module 12 Release Assessment and GO/HOLD Flow](assets/m12-release-decision.png)

> **Screenshot guide:** **1** Deploy known-good release (`20` marks) · **2** Run `smoke.py` + `ui.py` regression (`20` marks) · **3** Triage injected defect via KQL/App Settings (`25` marks) · **4** Fix or roll back, re-verify, and record **GO / HOLD** (`35` marks).

> **What each student does in M12:**
> - **Member 4 & 5 (Release & Fix Active Leads):** Trigger the Jenkins deploy, apply the approved fix or rollback after diagnosis, and restore settings.
> - **Member 1 & 2 (QA Regression):** Run initial and final `smoke.py`, `ui.py`, and browser checks on `$QaUrl`.
> - **Member 3 (Diagnostics & Decision Lead):** Inspect Application Insights KQL + App Settings to pinpoint the injected defect and lead the group's **GO / HOLD** sign-off.

Everything we practiced over the last 3 days comes together here. Your trainer will introduce an undisclosed, reversible defect into your group's QA environment **after** your initial regression passes. Coordinate inside your group of 5 to diagnose it using **smoke tests, KQL, and App Settings**, restore the healthy state, and make an evidence-backed **GO** or **HOLD** decision.

### Assessment Playbook & Triage Matrix

| Step | Time | Marks | What to run & capture |
|---|---:|---:|---|
| **1. Deploy known-good release** | 18 min | 20 | Trigger Jenkins `FAIL_GATE=false`; record Build number, Git commit ID, and `orderdesk-v3.sha256`. |
| **2. Run API, UI & load regression** | 16 min | 20 | Run `smoke.py $QaUrl`, `ui.py $QaUrl`, and `load.py $QaUrl` (`errors=0`). |
| **3. Investigate the injected defect** | 22 min | 25 | Re-run `smoke.py $QaUrl` to see which endpoint fails; query `requests` / `exceptions` in KQL and inspect App Settings. |
| **4. Fix or roll back safely** | 16 min | 20 | Remove bad App Setting (e.g., `LAB_DEFECT` / broken `BLOB_URL`) or redeploy known-good ZIP if artifact changed. |
| **5. Final GO / HOLD decision** | 12 min | 15 | Re-run `smoke.py` + `ui.py` + `load.py`; record final **GO** or **HOLD** in `reference/evidence.md`. |

Use this quick triage table during **Step 3**:

| Symptom observed | First KQL / Portal check | Likely root cause & fix |
|---|---|---|
| `/api/orders` returns `503` (`InvalidOperationException`) | `exceptions \| where timestamp > ago(15m)` + App Settings | `LAB_DEFECT=true` or invalid `SQL_CONNECTION` → delete/fix setting & restart |
| `/api/document` returns `503` | `requests \| where name has "document"` + `BLOB_URL` setting | Wrong `BLOB_URL` or missing `Storage Blob Data Reader` → restore URL/RBAC |
| `/api/config` returns `503` (`configured=false`) | App Service → **Environment variables** | Missing/broken `TRAINING_MARKER` Key Vault reference → restore reference |
| `/api/orders` slow (`>1000 ms`) | `requests \| summarize avg(duration) by name` | `LAB_DELAY=true` in App Settings → remove `LAB_DELAY` |
| `/health` returns old `release` | `$QaUrl/health` + Jenkins console | Bad/old ZIP deployed → redeploy known-good `orderdesk-v3.zip` |

![M12 End-to-End Triage and GO](assets/m12-triage-verification.png)

> **Remember:** Redeploying a ZIP does *not* reset App Settings—if a setting caused the fault, restore the setting as well. A passing release requires **both** clean regression tests and verified security/recovery evidence (passing score: 70/100; any critical safety or recovery failure is an automatic **HOLD**).

---

## Scripts, KQL & Helpers Behind the Scenes

| File / Folder | How It Works |
|---|---|
| [../shared/testing/](../shared/testing/README.md) | `smoke.py` (API contracts), `ui.py` (Playwright headless browser verification), `load.py` (20-request latency & RPS), `order_contract.py`, and `target_policy.py`. |
| [scripts/Invoke-QAExperiment.ps1](scripts/Invoke-QAExperiment.ps1) | Validates baseline (`Test-QATarget.ps1` + `smoke.py`), injects `Error` (`LAB_DEFECT=true`), `Delay` (`LAB_DELAY=true`), or `Dependency` (broken `BLOB_URL`), and restores settings automatically in `finally`. |
| [kql/queries.kql](kql/queries.kql) & [kql/workspace-queries.kql](kql/workspace-queries.kql) | Pre-built Kusto queries to list recent requests, isolate `503` failures, compute average/P95 latency, and correlate exceptions by `operation_Id`. |
| [../shared/env/](../shared/env/README.md) | `Test-QATarget.ps1` + `learner-day01.grp01..04.ps1` & `learner-days-2-and-3.grp01..04.ps1` (`M09`–`M12` target protection). |

## End-of-Course Cleanup

Wait for your trainer's confirmation before deleting or deallocating any Azure resources. Record your final evidence in [reference/evidence.md](reference/evidence.md) without any passwords, tokens, or secrets.
