[Course Overview](../README.md) · [Day 1](../day-01/) · [Day 2](../day-02/) · [Day 3](../day-03/) · [Shared Tools](../shared/)

# Day 3 — QA, Monitoring and Release Readiness

**7 hours | 4 mandatory modules (`M09`–`M12`) | Target: Day 2 QA App Service (`$QaUrl`, e.g., `https://grp01-nd26-qa.azurewebsites.net`)**

## Before We Begin

### Where to Run Commands (Pick One Place & Stay There)

| Place | Pre-installed Tools | Use It For Today (`M09`–`M12`) |
|---|---|---|
| **Azure Cloud Shell (PowerShell 7)** ⭐ *Recommended* | `az`, PowerShell 7, `git`, `python3` | **All Day 3 CLI, `smoke.py`, and `load.py` commands** |
| **Azure Portal (Incognito `Ctrl+Shift+N`)** | Web UI | `M10` App Insights **Failures / Performance / Logs (KQL)** · `M11` HTTPS, Storage & Key Vault audit |
| **Jenkins Web UI** (`https://azurelinuxvm.centralindia.cloudapp.azure.com/`) | Web UI | `M12` Deploy known-good release |
| **Dedicated Windows VM (`user01-vm`–`user20-vm`)** | Browser | Opening `$QaUrl`, Jenkins, and Azure Portal *(note: **`git` is NOT installed**)* |

### Group 1 Variable Reference (Replace `01` with `02`–`04` for your group)

| Variable | Group 1 Example (`user01`–`05`) |
|---|---|
| `$RG` / `$QaRG` | `grp01-rg` |
| `$QaApp` / `$QaUrl` | `grp01-nd26-qa` / `https://grp01-nd26-qa.azurewebsites.net` |
| `$Storage` / `$Container` | `grp01nd26st` / `orders-docs` |
| `$Vault` | `grp01-nd26-kv` |
| App Insights | `grp01-ai` |

### Setup & Baseline Check (Run Once)

> **Run in:** **Azure Cloud Shell (PowerShell 7)** *(self-contained — clones/pulls the repo, selects `MSDN`, loads your group env, verifies `$QaUrl`, and runs `smoke.py`)*  
> **Prerequisite:** Your Day 2 QA App (`grp0X-nd26-qa`) must be running with `orderdesk-v3.zip` deployed and App Settings (`SQL_CONNECTION`, `BLOB_URL`, `DATA_MODE=live`, `TRAINING_MARKER`, `APPLICATIONINSIGHTS_CONNECTION_STRING`) set.

```powershell
# 1. Clone/pull repo and step into day-03/
if (!(Test-Path "$HOME/azure-practical-training-3days-noida-2026")) {
    git clone https://github.com/atingupta2005/azure-practical-training-3days-noida-2026.git "$HOME/azure-practical-training-3days-noida-2026"
}
Set-Location "$HOME/azure-practical-training-3days-noida-2026/day-03"
git pull

# 2. Switch to MSDN subscription and load your group's env files (replace grp01 with grp02..grp04)
az account set --subscription "MSDN"
if (!(Test-Path ../shared/env/learner-day01.ps1)) { Copy-Item ../shared/env/learner-day01.grp01.ps1 ../shared/env/learner-day01.ps1 }
if (!(Test-Path ../shared/env/learner-days-2-and-3.ps1)) { Copy-Item ../shared/env/learner-days-2-and-3.grp01.ps1 ../shared/env/learner-days-2-and-3.ps1 }
. ../shared/env/learner-day01.ps1
. ../shared/env/learner-days-2-and-3.ps1
# Default env files set $QaUrl='PENDING_AFTER_M07' until M07 finishes; persist it into the file for Test-QATarget.ps1
if ($QaUrl -eq 'PENDING_AFTER_M07') {
    $QaUrl = "https://$QaApp.azurewebsites.net"
    (Get-Content ../shared/env/learner-days-2-and-3.ps1) -replace 'PENDING_AFTER_M07', $QaUrl | Set-Content ../shared/env/learner-days-2-and-3.ps1 -Encoding utf8
}

# 3. Verify target is QA (never Day 1) and run baseline smoke test
../shared/env/Test-QATarget.ps1
python3 ../shared/testing/smoke.py $QaUrl
if ($LASTEXITCODE -ne 0) { throw 'Baseline not ready; ask trainer for recovery' }
```

Expected output:
```text
Verified QA target: grp01-rg / grp01-nd26-qa
PASS health, version, orders, config, document
```

> **If `smoke.py` prints `FAIL: Order data mismatch`:** extra test rows were left in `dbo.Orders` during Day 2 `M05`. Re-run [../day-02/sql/02-reset.sql](../day-02/sql/02-reset.sql) in `orderdeskdb` so only `101 Ready` and `102 Pending` exist.

## Group Roles & Checkpoints

| Module | Active Lead (runs shared writes) | Other 4 teammates | What to verify |
|---|---|---|---|
| **M09** | **Member 1** (`load.py`) | Run `smoke.py`, complete UI browser checklist | `smoke.py`, UI checks, `load.py` (`errors=0`) |
| **M10** | **Member 2** (flips `LAB_DEFECT` / `LAB_DELAY`) | Run `queries.kql` in Portal Logs | `503` + `~1.2s` delay, `operation_Id`, restore |
| **M11** | **Member 3** (breaks & restores `BLOB_URL`) | Audit HTTPS, Blob privacy, IAM, KV RBAC | RBAC/HTTPS OK, `/api/document` `503` → `200` |
| **M12** | **Member 4 & 5** (Deploy & fix) | Regression + KQL triage + **GO / HOLD** | Diagnose defect, fix, final **GO / HOLD** |

See [expected outputs](reference/expected-outputs.md), [recovery guide](reference/recovery.md), [evidence sheet](reference/evidence.md), and [quick reference](reference/quick-reference.md) as needed.

---

<a id="lab-m09"></a>

## M09 — Azure Testing and QA (120 min)

![M09 Azure Testing and QA](assets/m09.png)

> **One-line tip:** Checking `/health` alone misses broken SQL/Key Vault/UI. `smoke.py` checks API contracts, the browser checklist verifies UI navigation, and `load.py` measures latency. *(In Production, set `ENABLE_QA_TOOLS=false` to hide the QA tabs.)*

### 1. API and integration test (35 min)

> **Run in:** Any browser (for `$QaUrl`), then **Azure Cloud Shell (PowerShell 7)** inside `day-03/`  
> **Who does this:** **All 5 members** check browser tabs; **Member 1 (Active Lead)** confirms `smoke.py`

1. Open `$QaUrl` (e.g., `https://grp01-nd26-qa.azurewebsites.net`) in your browser:
   - **Tab 1 (`Live SQL Orders`):** Confirm green status cards and orders `#101` (`Ready`), `#102` (`Pending`).
   - **Tab 2 (`Dependency SLA Inspector`):** Check ms response times for SQL, Key Vault, and Blob.
   - **Tab 3 (`QA Endpoint & Negative Runner`):** Click **Negative: GET /api/orders/999 (404)** and confirm `HTTP 404`.
2. Run the automated API & contract check:

```powershell
Invoke-RestMethod "$QaUrl/health"
Invoke-RestMethod "$QaUrl/api/orders"
Invoke-RestMethod "$QaUrl/api/config"
Invoke-RestMethod "$QaUrl/api/document"
python3 ../shared/testing/smoke.py $QaUrl
if ($LASTEXITCODE -ne 0) { throw 'Smoke failed; investigate before continuing' }
```

<details>
<summary><b>What do <code>smoke.py</code> and <code>load.py</code> actually do? (Click to view)</b></summary>

| Script | What it checks under the hood |
|---|---|
| [`shared/testing/smoke.py`](../shared/testing/smoke.py) *(27 lines)* | Validates URL (`target_policy.py`), then calls `/health` (`status=ok`, `release=v3`), `/api/orders` (exact `101 Ready`, `102 Pending` via `order_contract.py`), `/api/config` (`configured=True` from Key Vault), and `/api/document` (`orderdesk-document-ok` from Blob). In Jenkins `--stub` mode it skips Key Vault/Blob; `--force-fail` deliberately returns exit code `1`. |
| [`shared/testing/load.py`](../shared/testing/load.py) *(21 lines)* | Sends **20 sequential requests** to `/api/orders` (`0.25s` pause, `5s` timeout), checks HTTP `200` + valid order JSON each time, and prints `errors`, `error_pct`, `mean_ms`, `max_ms`, and `observed_rps` (exits `1` if `errors > 0`). |

</details>

Expected output:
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

### 2. Browser UI test (35 min)

> **Run in:** **Any Web Browser** (Chrome / Edge — **zero software install needed**)  
> **Who does this:** **All 5 members** (complete this UI checklist on `$QaUrl`, e.g., `https://grp01-nd26-qa.azurewebsites.net`)

1. Open `$QaUrl` and verify the header displays **`OrderDesk`** and **`Release: v3`**.
2. **Tab 1 (`1. Live SQL Orders`):** Confirm green status cards (`Service Health`, `Key Vault Config`, `Blob Document`) and rows **`#101 Ready`** and **`#102 Pending`**.
3. Type `101` into **Filter by Order ID** → confirm only `#101` shows; clear filter and click **Export CSV**.
4. **Tab 2 (`2. Dependency SLA Inspector`):** Click **Re-measure SLA** and confirm all 4 rows show **`200`** with response times (`ms`).
5. **Tab 3 (`3. QA Endpoint & Negative Runner`):** Click **GET /api/orders** (`200`), then **Negative: GET /api/orders/999 (404)** (`404`).
6. Click **View orders** in the top navigation bar → confirm the browser opens `/api/orders` showing `101 Ready` and `102 Pending`.


### 3. Short controlled load test (50 min)

> **Run in:** **Azure Cloud Shell (PowerShell 7)** inside `day-03/`  
> **Who does this:** **Member 1 (Active Lead)** runs `load.py` (one run per group); **Members 4 & 5** record metrics in `reference/evidence.md`

```powershell
../shared/env/Test-QATarget.ps1
python3 ../shared/testing/load.py $QaUrl
if ($LASTEXITCODE -ne 0) { throw 'HOLD: load test failed; investigate before M10' }
```

Sample output:
```text
requests=20 errors=0 error_pct=0 mean_ms=237.5 max_ms=485.0 observed_rps=2.05
```

**Pass criteria:** `errors=0` (`error_pct=0%`), `mean_ms < 500 ms`, `max_ms < 1000 ms`.

### 4. Built-in Azure QA & testing services (Azure Portal)

> **Run in:** **Azure Portal** (Incognito `Ctrl+Shift+N`)  
> **Who does this:** **All 5 members** (Group 1 examples shown; replace `01` with your group)

1. **App Service Health Check** *(auto-removes unhealthy instances)*:
   - Open **App Services → `grp01-nd26-qa` → Monitoring → Health check**.
   - Check **Enable**, set **Path** to **`/health`**, and click **Save**.
   - Wait 1–2 minutes and refresh to confirm instance status shows **`Healthy`**.
2. **Application Insights Availability Test** *(synthetic global uptime monitoring)*:
   - Open **Application Insights → `grp01-ai` → Investigate → Availability**.
   - Click **+ Add Standard test**.
   - Enter **Test name:** `orderdesk-qa-health`, **URL:** `https://grp01-nd26-qa.azurewebsites.net/health`, **Test frequency:** `5 minutes`, keep **Parse dependent requests** unchecked, and click **Create**.
   - After ~5 minutes, confirm green **`100%` Availability** chart appears.
3. **Azure Load Testing** *(managed cloud scale testing beyond `load.py`)*:
   - In the Azure Portal top search bar, search for **`Azure Load Testing`** (under **Azure App Testing**).
   - Click **+ Create** → **Resource group:** `grp01-rg` · **Name:** `grp01-lt` · **Location:** `Central India` → **Review + create → Create**.
   - Open **`grp01-lt`** → under **Get started**, click **Create** below **Create by adding HTTP requests**.
   - On the **Create a URL-based test → Basics** tab:
     - **Test name:** `orderdesk-qa-load`
     - **Test description:** `Day 3 M09 QA load test`
     - **Uncheck `Enable advanced settings`** *(starts checked by default — unchecking reveals the simple single-URL form)*
     - **Test URL:** `https://grp01-nd26-qa.azurewebsites.net/api/orders` *(replace `grp01` for your group)*
     - **Specify load:** Keep **`Virtual users`** selected
     - **Number of virtual users:** Change `50` → **`5`** *(safe for `B1`)*
     - **Test duration (seconds):** **`60`** · **Ramp-up time (seconds):** **`10`**
   - Click **Review + create → Create** (starts the run automatically; takes ~2–3 minutes).
   - Review the **Client-side metrics** dashboard: **Total requests**, **Response time (avg / p90 / p95 / p99)**, **Error %** (confirm `0%`), and **Requests/sec**.
   - *(Optional cleanup: delete `grp01-lt` after Day 3 ends if not reused.)*

---

<a id="lab-m10"></a>

## M10 — Monitoring and Troubleshooting (120 min)

![M10 Monitoring and Troubleshooting](assets/m10.png)

### 1. Inspect the healthy baseline (20 min)

> **Run in:** **Azure Portal** (`Application Insights` → `grp0X-ai`, e.g., `grp01-ai`)  
> **Who does this:** **All 5 members**

1. Open **Application Insights → `grp01-ai`** (use your group number).
2. Click **Investigate → Failures** **(1)** → confirm you are on the **Operations** tab **(2)** → set **Time range** to **Last 30 minutes** *(you can click **View in Logs** **(3)** at the top later to jump straight into KQL)*.

![Azure Portal Application Insights Failures](assets/portal-appinsights-failures.png)

**How to read the `Failures` screen (tabs & sections):**

| UI Control / Section | Plain-English Meaning |
|---|---|
| **`Server` / `Browser` toggle** | Switch between backend API errors (`Server` — what we use today) vs client-side JavaScript errors (`Browser`). |
| **`Operations` tab** | Incoming API endpoints (e.g., `GET /api/orders`, `GET /favicon.ico`) showing **COUNT (FAILED)** vs total **COUNT**. |
| **`Dependencies` tab** | Outgoing calls your app makes to **Azure SQL**, **Blob Storage**, or **Key Vault** — shows which backend dependency failed. |
| **`Exceptions` tab** | Code exceptions thrown inside `.NET` (e.g., `InvalidOperationException` when `LAB_DEFECT=true`). |
| **`Roles` tab** | Which App Service / instance generated the errors (useful when running multiple apps or scaled instances). |
| **Red chart (`Failed request count`)** | Spikes whenever HTTP `4xx`/`5xx` responses happen (note: browser `GET /favicon.ico` or negative `/api/orders/999` `404`s appear here too — focus on **`5xx`** / `503`!). |
| **Green chart (`Request count`)** | Total incoming traffic volume — jumps sharply during your **`M09` Azure Load Testing** run. |
| **Right panel (`Top 3 response codes`, `exception types`, `failed dependencies`) + `2 Samples`** | Summarizes the exact error codes and lets you click **`N Samples`** to open the full End-to-end transaction trace (`operation_Id`). |

3. Click **Investigate → Performance** **(1)** → record baseline **Avg / 95th** duration **(3)**.

![Azure Portal Application Insights Performance](assets/portal-appinsights-performance.png)

### 2. Run the Error and Delay experiments (40 min)

> **Run in:** **Azure Portal** (`App Services` → `grp01-nd26-qa` → **Settings → Environment variables**)  
> **Who does this:** **Member 2 (Active Lead)** flips one flag at a time; **other teammates** watch **Failures** & **Performance** in `grp01-ai`.

1. Open **App Services → `grp01-nd26-qa` → Settings → Environment variables**.
2. Click **+ Add** (or edit existing) → **Name:** `LAB_DEFECT`, **Value:** `true` → **Apply → Apply → Confirm**.
3. Wait ~60s, refresh **`https://grp01-nd26-qa.azurewebsites.net/api/orders`** (confirm **`HTTP 503`**) and **`/health`** (stays **`HTTP 200`**).
4. Set **`LAB_DEFECT`** back to **`false`** → **Apply → Confirm**.
5. Repeat with **`LAB_DELAY` = `true`** → refresh **`/api/orders`** (notice **`~1.2s` slowdown**) → set **`LAB_DELAY`** back to **`false`** → **Apply → Confirm**.

Expected output:
```text
Observed expected 503 and process health 200
Restored and smoke passed at ...
```

### 3. Investigate with KQL (40 min)

> **How to reach this screen:** **Azure Portal** → search **Application Insights** → open **`grp01-ai`** *(replace `01` with your group)* → left menu: **Monitoring → Logs** *(if a **Queries** popup opens, click **×** to close it)*.  
> **Why use Logs (KQL)?** The **Failures** and **Performance** charts show *summaries*; **Logs** lets you write exact **KQL (Kusto Query Language)** queries — similar to SQL for logs — to inspect individual requests, calculate **P95 latency**, and match a failing `503` request to its exact `.NET` exception using **`operation_Id`**.  
> **Who does this:** **All 5 members** — set **Time range = Last 30 minutes**, switch the editor dropdown to **`KQL mode`** (if shown), paste **one query at a time**, and click **Run**.

![Azure Portal Application Insights Logs (KQL)](assets/portal-appinsights-logs.png)

**Query 1 — Recent requests:**
```kusto
requests
| where timestamp > ago(30m)
| project timestamp, name, resultCode, success, duration, operation_Id
| order by timestamp desc
```

**Query 2 — Failed `503` requests (copy an `operation_Id`):**
```kusto
requests
| where timestamp > ago(30m)
| where success == false
| project timestamp, name, resultCode, operation_Id
```

**Query 3 — Avg & P95 latency (`Delay` proof):**
```kusto
requests
| where timestamp > ago(30m)
| summarize count(), avg(duration), percentile(duration,95) by name
```

**Query 4 — Correlate the exact exception:**
```kusto
exceptions
| where timestamp > ago(30m)
| project timestamp, type, outerMessage, operation_Id
```

![Application Insights KQL Query Results](assets/m10-kql-results.png)

![M10 KQL Correlation Output](assets/m10-kql-query-examples.png)

### 4. Confirm recovery (20 min)

> **Run in:** **Azure Cloud Shell (PowerShell 7)** inside `day-03/`

```powershell
../shared/env/Test-QATarget.ps1
python3 ../shared/testing/smoke.py $QaUrl
if ($LASTEXITCODE -ne 0) { throw 'HOLD: recovery not verified' }
```

Expected output: `PASS health, version, orders, config, document`

---

<a id="lab-m11"></a>

## M11 — Security and Resilience (60 min)

![M11 Security and Resilience](assets/m11.png)

### 1. Audit permissions and exposure (30 min)

> **Run in:** **Azure Portal**  
> **Who does this:** **All 5 members** (Group 1 examples shown; replace `01` with your group)

1. **App Service (`grp01-nd26-qa`):** **Identity** → `System assigned = On`; **Configuration** → `HTTPS only = On`, `Minimum Inbound TLS Version = 1.2`.

![Azure Portal App Service Configuration HTTPS Only](assets/portal-appservice-https.png)

2. **Storage (`grp01nd26st`):** **Containers** → `identity-proof` and `orders-docs` both **`Private`**; **Access control (IAM)** → `Storage Blob Data Reader` assigned only to Managed Identities (no account keys in App Settings).

![Azure Portal Storage Containers Private Access](assets/portal-storage-containers.png)

![Azure Portal Storage Account IAM Role Assignments](assets/portal-storage-iam.png)

3. **Key Vault (`grp01-nd26-kv`):** **Access configuration** → **Azure RBAC** enabled; **IAM** → `Key Vault Secrets User` assigned to your App Service Managed Identity.
4. **Azure SQL (`orderdeskdb`):** In **`grp01-nd26-qa` → Settings → Environment variables → `SQL_CONNECTION`**, confirm it uses **`Authentication=Active Directory Managed Identity`** — **no** `User ID=` / `Password=` or `sqladmin` credentials. *(Inside SQL, the app identity only has `SELECT` on `dbo.Orders`, not `db_owner`.)*

### 2. Simulate a dependency failure (30 min)

> **Run in:** **Azure Portal** (`App Services` → `grp01-nd26-qa` → **Settings → Environment variables**) + **Browser**  
> **Why:** Points `BLOB_URL` to a missing blob (`missing-training-file.txt`) to prove `/health` stays **`200`** while `/api/document` fails gracefully with **`503`**.  
> **Who does this:** **Member 3 (Active Lead)**

1. Open **App Services → `grp01-nd26-qa` → Settings → Environment variables**.
2. Click **`BLOB_URL`**, change the value to:
   `https://grp01nd26st.blob.core.windows.net/orders-docs/missing-training-file.txt` *(replace `grp01` for your group)*
3. Click **Apply → Apply → Confirm** and wait **~90–120 seconds** for the app to restart.
4. Open both URLs in your browser:
   - **`https://grp01-nd26-qa.azurewebsites.net/health`** → **`HTTP 200`**: `{"status":"ok","release":"v3"}`
   - **`https://grp01-nd26-qa.azurewebsites.net/api/document`** → **`HTTP 503`** *(blank/error page — dependency broken, app still alive)*
5. Restore **`BLOB_URL`** back to:
   `https://grp01nd26st.blob.core.windows.net/orders-docs/proof.txt`
6. Click **Apply → Apply → Confirm**, wait **~90–120 seconds**, and refresh **`https://grp01-nd26-qa.azurewebsites.net/api/document`** → **`HTTP 200`**:
   ```json
   {"document":"orderdesk-document-ok\n"}
   ```

---

<a id="lab-m12"></a>

## M12 — End-to-End Release Assessment (120 min)

> **Purpose:** This capstone release-readiness lab brings together **Day 2 CI/CD** (Jenkins deployment & artifact checks) and **Day 3 QA** (API/UI/load testing, App Insights KQL troubleshooting, security verification, and safe recovery). Instead of trusting `/health 200` alone, your group proves a release is truly healthy, diagnoses an injected production-like defect, recovers safely, and makes an evidence-backed **GO / HOLD** release decision.

![M12 End-to-End Assessment](assets/m12.png)
![Module 12 Release Assessment and GO/HOLD Flow](assets/m12-release-decision.png)

> **Who does this:** **Member 4 & 5** (Jenkins deploy + fix/rollback) · **Member 1 & 2** (`smoke.py` + browser UI checklist + `load.py`) · **Member 3** (KQL triage + **GO / HOLD** sign-off)

| Step | Time | Marks | Run & Verify |
|---|---:|---:|---|
| **1. Deploy release** | 18 min | 20 | Jenkins `FAIL_GATE=false`; record Build #, Git commit, SHA256 |
| **2. Regression suite** | 16 min | 20 | `python3 ../shared/testing/smoke.py $QaUrl`, browser UI check, `load.py $QaUrl` (`errors=0`) |
| **3. Triage injected defect** | 22 min | 25 | Re-run `smoke.py $QaUrl`; check KQL + App Settings using table below |
| **4. Fix or roll back** | 16 min | 20 | Restore bad App Setting or redeploy known-good `orderdesk-v3.zip` |
| **5. Final GO / HOLD** | 12 min | 15 | Re-run `smoke.py` + browser UI check + `load.py`; record decision in `reference/evidence.md` |

| Failing Check | Check First | Root Cause & Fix |
|---|---|---|
| `/api/orders` → `503` (`InvalidOperationException`) | `exceptions` KQL + App Settings | `LAB_DEFECT=true` or bad `SQL_CONNECTION` → fix & restart |
| `/api/document` → `503` | `BLOB_URL` + Storage IAM | Wrong URL or missing `Storage Blob Data Reader` |
| `/api/config` → `503` (`configured=false`) | App Service **Environment variables** | Missing/broken `TRAINING_MARKER` Key Vault ref |
| `/api/orders` slow (`>1000 ms`) | `requests \| summarize avg(duration) by name` | `LAB_DELAY=true` → set `false` or delete |
| `/health` old `release` | `$QaUrl/health` + Jenkins console | Old ZIP deployed → redeploy `orderdesk-v3.zip` |

> **Passing score:** `70/100` (any critical security or recovery failure = automatic **HOLD**). Redeploying a ZIP does **not** reset App Settings — fix settings explicitly.

### Step-by-Step Instructions (`M12`)

#### 1. Deploy known-good release (18 min)
> **Run in:** **Jenkins Web UI** (`https://azurelinuxvm.centralindia.cloudapp.azure.com/`)
1. Open **`orderdesk-qa-demo`** → click **Build with Parameters**. *(Do **not** run the unconfigured template `orderdesk-qa-pipeline`, which waits for placeholder agent label `REPLACE_WITH_ASSIGNED_AGENT_LABEL`.)*
2. Keep **`FAIL_GATE = false`** → click **Build**.
3. Confirm all stages turn **green** (`SUCCESS`) and note the **Build #**, **Git commit ID**, and **`orderdesk-v3.sha256`**.

#### 2. Run regression checks (16 min)
> **Run in:** **Azure Cloud Shell (PowerShell 7)** inside `day-03/` + **Browser**
1. Run `smoke.py` and `load.py` against `$QaUrl` *(Group 1 example: `https://grp01-nd26-qa.azurewebsites.net`)*:
   ```powershell
   python3 ../shared/testing/smoke.py $QaUrl
   python3 ../shared/testing/load.py $QaUrl
   ```
   Sample live output:
   ```text
   PASS health, version, orders, config, document
   requests=20 errors=0 error_pct=0 mean_ms=241.4 max_ms=359.0 observed_rps=2.04
   ```
2. Complete the **Browser UI check** *(Group 1 examples — replace `grp01` for your group)*:
   - **`https://grp01-nd26-qa.azurewebsites.net`** — confirm header shows **`OrderDesk`** and **`Release: v3`**, and orders **`#101 Ready`** and **`#102 Pending`**
   - **`https://grp01-nd26-qa.azurewebsites.net/api/orders`** — confirm JSON shows `101 Ready` and `102 Pending`
   - **`https://grp01-nd26-qa.azurewebsites.net/api/orders/999`** — confirm negative check returns **`HTTP 404`** (`{"error":"Order 999 not found"}`)

#### 3. Inject & triage a defect (22 min)
> **Run in:** **Azure Portal** (`grp01-nd26-qa` → **Environment variables** & `grp01-ai` → **Monitoring → Logs**) + **Azure Cloud Shell**
1. **Inject a fault (self-service — pick ONE):** **Member 4 or 5** opens **App Services → `grp01-nd26-qa` → Settings → Environment variables**, applies **one** change below, clicks **Apply → Apply → Confirm**, and waits **~90–120 seconds**:
   - **Option:** set **`LAB_DEFECT`** = **`true`** *(causes `/api/orders` → `503`)*
   - **Or:** change **`BLOB_URL`** ending from `proof.txt` to **`missing-training-file.txt`** *(causes `/api/document` → `503`)*
   *(Team tip: let the rest of your group diagnose which fault you picked without telling them!)*
2. Re-run `smoke.py` in **Azure Cloud Shell**:
   ```powershell
   python3 ../shared/testing/smoke.py $QaUrl
   ```
   Expected failure output: `FAIL: HTTPError` (exit code `1`).
3. Check **which endpoint failed** by opening `/health`, `/api/orders`, `/api/config`, and `/api/document` in your browser (or running `Invoke-RestMethod`).
4. In **Azure Portal → `grp01-ai` → Monitoring → Logs** (*Last 30 minutes*), run:
   ```kusto
   requests
   | where timestamp > ago(30m) and success == false
   | project timestamp, name, resultCode, duration, operation_Id
   | order by timestamp desc
   ```
5. Open **App Services → `grp01-nd26-qa` → Settings → Environment variables** and match the broken setting (`LAB_DEFECT`, `LAB_DELAY`, `BLOB_URL`, `TRAINING_MARKER`, or `SQL_CONNECTION`) against the triage table above.

#### 4. Fix or roll back safely (16 min)
> **Run in:** **Azure Portal** (`grp01-nd26-qa` → **Settings → Environment variables**)
1. Restore the broken setting (Group 1 examples — replace `grp01` for your group):
   - **`LAB_DEFECT` / `LAB_DELAY`** → change `true` back to **`false`**
   - **`BLOB_URL`** → `https://grp01nd26st.blob.core.windows.net/orders-docs/proof.txt`
   - **`TRAINING_MARKER`** → `@Microsoft.KeyVault(VaultName=grp01-nd26-kv;SecretName=training-marker)`
2. Click **Apply → Apply → Confirm** and wait **~90–120 seconds** for the `B1` container to restart *(brief `503` or timeout during restart is normal)*.
   *(If the deployed ZIP itself was broken, re-run Jenkins **`FAIL_GATE = false`** or `az webapp deploy` with `day-02/orderdesk-v3.zip`.)*

#### 5. Re-verify & record GO / HOLD decision (12 min)
> **Run in:** **Azure Cloud Shell (PowerShell 7)** inside `day-03/`
1. Re-run `smoke.py` and `load.py`:
   ```powershell
   python3 ../shared/testing/smoke.py $QaUrl
   python3 ../shared/testing/load.py $QaUrl
   ```
2. Check every **GO / HOLD** box:
   - [ ] `smoke.py` prints `PASS health, version, orders, config, document`
   - [ ] `load.py` prints `errors=0` (`error_pct=0`)
   - [ ] `/api/orders/999` returns `HTTP 404`
   - [ ] App Service `HTTPS only = On`, Blob containers **`Private`**, `SQL_CONNECTION` uses Managed Identity
> **Why `GO / HOLD`?** Because this is a small lab app, once you fix the fault in Step 4 your group **will** finish at **`GO`**. We practice the **HOLD** concept because in real production teams, you never ship just because `/health` returns `200` — you declare **`HOLD`** while any check is broken (Step 3), fix it, re-run every check, and only then flip **`HOLD` → `GO`**.

3. Record your decision in [reference/evidence.md](reference/evidence.md) and post your group's final **`GO`** (all checks pass) or **`HOLD`** (any critical failure) in your `#group-0X` Mattermost channel with Build # and `mean_ms`.
