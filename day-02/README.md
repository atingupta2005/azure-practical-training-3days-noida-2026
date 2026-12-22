[Course Overview](../README.md) · [Day 1](../day-01/) · [Day 2](../day-02/) · [Day 3](../day-03/) · [Shared Tools](../shared/)

# Day 2 — Data, Configuration and Automation

**7 hours | 4 mandatory modules (`M05`–`M08`) | OrderDesk V3**

## Before We Begin

Yesterday we got **OrderDesk** (`v1` and `v2`) running with static sample data. Today, we turn OrderDesk into a real data-driven app (`v3`), connect it to **Azure Blob Storage**, **Azure SQL**, and **Azure Key Vault**, and then automate our QA environment and CI/CD pipeline using **Terraform** and **Jenkins**.

### How we work today

**Simple Rule — Where to Run Commands (Pick One Place & Stay There):**

| Place | Pre-installed Tools | Use It For Today (`M05`–`M08`) |
|---|---|---|
| **Azure Cloud Shell (PowerShell)** ⭐ *Recommended* | `az`, PowerShell 7, `git`, `terraform`, `python3` | **All Day 2 CLI, PowerShell, and Terraform commands** |
| **Azure Portal (Incognito / InPrivate `Ctrl+Shift+N`)** | Web UI | `M05` Storage upload & SQL Query Editor · `M06` Key Vault & App Settings · Portal verification |
| **Jenkins Web UI** (`https://azurelinuxvm.centralindia.cloudapp.azure.com/`) | Web UI | `M08` Running builds & checking Stage View / console logs |
| **Dedicated Windows VM (`user01-vm`–`user20-vm`)** | Browser *(note: **`git` is NOT installed**)* | Opening Azure Portal, OrderDesk, Jenkins, and Mattermost in a clean browser — **do not run `git clone` / Day 2 PowerShell scripts here unless you install Git first** |
| **Apache Guacamole** (`https://azurelinuxvm.centralindia.cloudapp.azure.com/guacamole/`) | **Linux Bash**, `az`, `git`, `terraform`, `python3`, `.NET 10` | Optional for `M07` **Bash** Terraform block or inspecting `Jenkinsfile` *(press `Ctrl+Alt+Shift` for clipboard)* |

- **Work together in your group of 5:** Your group shares one SQL database, Storage container, Key Vault, Terraform state (`M07`), and Jenkins job (`M08`). Pick one **Active Lead** per module—the one teammate running shared `az webapp deploy`, `terraform apply`, and Jenkins builds so teammates don't overwrite each other's state—while the other 4 teammates verify Portal state, inspect plans/logs, and test endpoints.
- **Mattermost Chat (Q&A & Team Coordination):** `https://azurelinuxvm.centralindia.cloudapp.azure.com/chat/` (use `#doubts-questions` and your private `#group-01`–`#group-04` channel).
- **Keep Day 1 healthy:** Day 1's App Service is our starting target for `M05` and `M06` (IIS on the Windows VM is not changed today).

<details>
<summary>Optional: Apache Guacamole Bash Terminal screenshots</summary>

![Apache Guacamole Sign-In](assets/guacamole-login.png)

![Apache Guacamole Browser Terminal](assets/guacamole-terminal.png)

> **Screenshot guide:** **1** Open `https://azurelinuxvm.centralindia.cloudapp.azure.com/guacamole/` (HTTP `:80` also preserved) · **2** Sign in as `user01`–`user20` · **3** Open your Linux Terminal · **4** Run `git clone`, `az login`, and `terraform`.

</details>

- **Keep your environment files private (Cloud Shell setup):**
  1. Open **Azure Cloud Shell (PowerShell)** (`>_` icon in the Azure Portal) and switch to `day-02/` *(if you have not cloned the repo in Cloud Shell yet, run `git clone https://github.com/atingupta2005/azure-practical-training-3days-noida-2026.git` first)*:

```powershell
cd ~/azure-practical-training-3days-noida-2026/day-02
git pull
```

  2. Check your active Azure subscription (if you have more than one, switch to **`MSDN`** before loading the group files):

```powershell
az account list --query "[].{name:name,id:id,isDefault:isDefault}" -o table
# If MSDN is not default, switch with:
az account set --subscription "MSDN"
```

  3. Copy your group's pre-filled non-secret config into `../shared/env/learner-day01.ps1` and `learner-days-2-and-3.ps1` *(replace `grp01` with `grp01`–`grp04` for your group)*:

```powershell
Copy-Item ../shared/env/learner-day01.grp01.ps1 ../shared/env/learner-day01.ps1
Copy-Item ../shared/env/learner-days-2-and-3.grp01.ps1 ../shared/env/learner-days-2-and-3.ps1
```

  *(Tip: Once Module 7 finishes provisioning `grp0X-nd26-qa`, the apply snippet automatically updates `$QaUrl` inside `../shared/env/learner-days-2-and-3.ps1`.)* See [../shared/lab-matrix.md](../shared/lab-matrix.md) for the full student/VM/tool reference across Days 1–3.

Let's load your assigned variables and verify your Azure CLI, Terraform, Git, and Python tools before starting `M05`:

```powershell
$CourseRoot = (Get-Location).Path
. ../shared/env/learner-day01.ps1
. ../shared/env/learner-days-2-and-3.ps1
foreach ($name in @('Subscription','Tenant','RG','App','AppUrl','Storage','Container','SqlServer','Db','Vault','QaRG','QaApp','QaRegion')) {
    $value = Get-Variable -Name $name -ValueOnly -ErrorAction Stop
    if ([string]::IsNullOrWhiteSpace($value) -or $value -eq 'REPLACE') { throw "Missing assigned value: $name" }
}
if ($QaApp -eq $App) { throw 'QA App Service must differ from Day 1 App Service' }
az account set --subscription $Subscription
if ($LASTEXITCODE -ne 0) { throw 'Cannot select subscription' }
$ctx = az account show -o json | ConvertFrom-Json
if ($LASTEXITCODE -ne 0 -or $ctx.id -ne $Subscription -or $ctx.tenantId -ne $Tenant) { throw 'Wrong Azure context' }
```

| Variable | Group 1 Example (`user01`–`05`) | Other Groups |
|---|---|---|
| `$RG` / `$QaRG` | `grp01-rg` | Replace `01` with `02`–`04` |
| `$App` / `$AppUrl` | `grp01-nd26-app` / `https://grp01-nd26-app.azurewebsites.net` | Replace `01` with `02`–`04` |
| `$Storage` / `$Container` | `grp01nd26st` / `orders-docs` | Replace `01` with `02`–`04` |
| `$SqlServer` / `$Db` | `grp01-nd26-sql` / `orderdeskdb` | Replace `01` with `02`–`04` |
| `$Vault` | `grp01-nd26-kv` | Replace `01` with `02`–`04` |
| `$QaApp` / `$QaUrl` | `grp01-nd26-qa` / `https://grp01-nd26-qa.azurewebsites.net` | Replace `01` with `02`–`04` |

| Module | Active Lead (runs shared writes) | What the other 4 teammates do | What to verify | Reference |
|---|---|---|---|---|
| **M05** | **Member 4** (SQL/Blob/V3 deploy) | Inspect Blob container, SQL `Orders` rows, and test `/api/orders` & `/api/document` in browser | `proof.txt` in Blob, SQL `Orders` seeded (`101 Ready`, `102 Pending`), `v3` live | [M05](#lab-m05) |
| **M06** | **Member 4** (Key Vault & App Settings) | Watch green checkmark in Portal Environment variables & test `/api/config` (`200` / `503`) | Key Vault reference returns `configured=true`, missing config returns `503`, then recovers | [M06](#lab-m06) |
| **M07** | **Member 5** (Terraform `plan`/`apply`) | Review `terraform plan` output, run `check_plan.py` logic, verify new QA App in Portal | Saved plan passes `check_plan.py`, new QA App Service + Managed Identity created | [M07](#lab-m07) |
| **M08** | **Member 5** (Jenkins job runs) | Watch pipeline console logs, verify SHA256 artifact & skipped deploy on `FAIL_GATE=true` | Pipeline builds & passes smoke test, negative quality gate stops bad deploy | [M08](#lab-m08) |

See [expected outputs](reference/expected-outputs.md), [recovery guide](reference/recovery.md), and [evidence sheet](reference/evidence.md) whenever you need examples or troubleshooting help.

---

<a id="lab-m05"></a>

## M05 — Storage and Databases (120 min)

![M05 Storage and Databases](assets/m05-board.png)

> **What each student does in M05:**
> - **Member 4 (Active Lead):** Upload `proof.txt` to `grp0Xnd26st`, run `01-migrate.sql` & `02-reset.sql` in SQL Query Editor, and deploy `orderdesk-v3.zip` + App Settings.
> - **Member 1 & 2 (Data Verifiers):** Inspect `proof.txt` in Portal Storage Browser and verify `dbo.Orders` rows (`101 Ready`, `102 Pending`) after reset.
> - **Member 3 & 5 (API & Evidence):** Test `$AppUrl/api/orders` and `$AppUrl/api/document` in browser, run `wait_readiness.py --phase data`, and log results in `reference/evidence.md`.

Right now, OrderDesk returns hard-coded orders. In real life, orders live in a relational database (**Azure SQL Database**) and supporting documents live in object storage (**Azure Blob Storage**, inside a Storage Account container like `orders-docs`). Instead of storing a storage key or SQL password inside config files, **OrderDesk V3** authenticates to both services using its **App Service Managed Identity** (`Azure AD / Entra Authentication`).

### 1. Upload a document to Blob Storage

> **Run in:** **Azure Portal** (Storage accounts → Storage browser)  
> **Who does this:** **Member 4 (Active Lead)** uploads `proof.txt` to `orders-docs`; **Members 1, 2, 3, 5** refresh **Storage browser** in Azure Portal to confirm `proof.txt` appears

1. In the **Azure Portal**, search for **Storage accounts** and open your group's storage account (`$Storage`, e.g., `grp01nd26st`).
2. In the left menu, click **Storage browser** (or **Data storage → Containers**).
3. Open the **`orders-docs`** container.
4. Click **Upload**.
5. Click **Browse for files** and select [sql/proof.txt](sql/proof.txt).
6. Check **Overwrite if files already exist** and click **Upload**.
7. Confirm `proof.txt` appears in the `orders-docs` container list.

![Azure Portal Storage Browser](assets/portal-storage-orders-docs.png)

> **Screenshot guide:** **1** Open **Storage browser** · **2** Select `orders-docs` · **3** Click **Upload** · **4** Confirm `proof.txt` appears in the list.

![Azure Portal Upload Blob Panel](assets/portal-storage-upload-blob.png)

> **Screenshot guide:** **1** Click **Browse for files** and select `day-02/sql/proof.txt` · **2** Check **Overwrite if files already exist** · **3** Click **Upload**.

<details>
<summary>Optional: Upload proof.txt using Azure CLI</summary>

> **Run in:** **Azure Cloud Shell (PowerShell)** inside `day-02/`  
> **Why:** Uploads `sql/proof.txt` to Blob Storage via Entra login (`--auth-mode login`) and lists the container to confirm it arrived (same result as the Portal upload above).

```powershell
../shared/env/Test-Day01Target.ps1
az storage blob upload --account-name $Storage --container-name $Container --name proof.txt --file ./sql/proof.txt --auth-mode login --overwrite true
az storage blob list --account-name $Storage --container-name $Container --auth-mode login --query '[].name' -o table
```

Expected output:
```text
Result
---------
proof.txt
```

> **Note:** If you get a `403` permission error, your account needs the `Storage Blob Data Contributor` role on the storage account.

</details>

### 2. Run the SQL migration and reset script

> **Run in:** **Azure Portal** (Azure SQL Database → Query editor)  
> **Who does this:** **Member 4 (Active Lead)** runs `01-migrate.sql` and `02-reset.sql`; **Members 1, 2, 3, 5** follow along and verify `101 Ready` / `102 Pending`

1. In the **Azure Portal**, search for **SQL databases** and open **`orderdeskdb`** (on your group's server `grp0X-nd26-sql`).

![Azure Portal SQL Database Overview](assets/portal-sql-orderdeskdb.png)

> **Screenshot guide:** **1** Open **Query editor** · **2** Use **Set server firewall** if your client IP needs access · **3** Confirm the **Server name** (`grp0X-nd26-sql.database.windows.net`).
2. In the left menu, click **Query editor (preview)** **(1)** and sign in with your trainer-provided `sqladmin` credentials **(2 → 3)** (or click **Continue as ...** **(4)** if Entra ID is enabled).

![Azure Portal SQL Query Editor](assets/portal-sql-query-editor.png)

> **Screenshot guide:** **1** Open **Query editor** · **2–3** Enter `sqladmin` login + password and click **OK** · **4** Or sign in via **Microsoft Entra authentication**.
3. First check that you are in the right database:
   ```sql
   SELECT DB_NAME() AS CurrentDatabase;
   ```
4. Paste and click **Run** on [sql/01-migrate.sql](sql/01-migrate.sql) to create the `dbo.Orders` table if it does not exist yet.
5. Paste and click **Run** on [sql/02-reset.sql](sql/02-reset.sql) to seed the baseline rows (`101 Ready` and `102 Pending`).
6. Practice resetting data: run `UPDATE dbo.Orders SET Status='Pending' WHERE Id=101;`, then run `02-reset.sql` again to watch row `101` return to `Ready`.

> **Tip (if Azure Portal Query Editor is slow):** The `dbo.Orders` baseline rows (`101 Ready`, `102 Pending`) and Managed Identity `SELECT` grants are already pre-seeded across `grp01`–`grp04` — you can verify them directly in Step 3 via `/api/orders`.

### 3. Deploy OrderDesk V3 and verify live data

> **Run in:** **Azure Cloud Shell (PowerShell)** inside `day-02/` *(do **not** paste PowerShell into Guacamole Bash or onto your Windows VM without Git)*  
> **Who does this:** **Member 4 (Active Lead)** deploys `orderdesk-v3.zip` and sets App Settings; **All 5 members** open `$AppUrl/api/orders` and `$AppUrl/api/document` in their browser

Your trainer pre-configured each group's App Service Managed Identity (e.g., `grp01-nd26-app`) with **`Storage Blob Data Reader`** on your Storage Account (e.g., `grp01nd26st`) and SQL **`SELECT`** on `dbo.Orders` in `orderdeskdb` (see [sql/03-app-access.template.sql](sql/03-app-access.template.sql) and [../shared/optional-resource-creation.md](../shared/optional-resource-creation.md)).

<details>
<summary>How your trainer pre-configured this (Group 1 example — already done, for learning)</summary>

1. **Enable System-Assigned Managed Identity on the App Service**
   - *Portal:* Open **`grp01-nd26-app`** → **Settings → Identity → System assigned → On → Save**.
   - *CLI:*

```powershell
az webapp identity assign -g grp01-rg -n grp01-nd26-app
```

2. **Grant `Storage Blob Data Reader` on the Storage Account (`grp01nd26st`)**
   - *Portal:* Open **`grp01nd26st`** → **Access control (IAM) → + Add → Add role assignment** → Role: **`Storage Blob Data Reader`** → Assign access to: **Managed identity → App Service → `grp01-nd26-app`** → **Review + assign**.
   - *CLI:*

```powershell
$appPrincipalId = az webapp identity show -g grp01-rg -n grp01-nd26-app --query principalId -o tsv
$storageId = az storage account show -g grp01-rg -n grp01nd26st --query id -o tsv
az role assignment create --assignee-object-id $appPrincipalId --assignee-principal-type ServicePrincipal --role "Storage Blob Data Reader" --scope $storageId
```

3. **Grant SQL `SELECT` on `dbo.Orders` in `orderdeskdb`**
   - *Azure Portal:* Open **`orderdeskdb`** → **Query editor** → sign in as the **Microsoft Entra ID admin** *(required for `FROM EXTERNAL PROVIDER`)* and run:

```sql
CREATE USER [grp01-nd26-app] FROM EXTERNAL PROVIDER;
GRANT SELECT ON OBJECT::dbo.Orders TO [grp01-nd26-app];
```
   - *(Replace `grp01` with `grp02`–`grp04` for the other groups.)*

</details>

**What this step does (4 simple actions — NOT running SQL queries):**
1. **`Test-Day01Target.ps1`** — Safety check confirming you are in the right subscription/group and targeting `grp0X-nd26-app` with Managed Identity enabled.
2. **`az webapp deploy ... orderdesk-v3.zip`** — Uploads **OrderDesk V3** code to your App Service *(can also be done via Kudu Zip Push Deploy)*.
3. **`SQL_CONNECTION`, `BLOB_URL`, `DATA_MODE=live`** — Saves those 3 **Environment variables** on your App Service *(uses temporary `appsettings.tmp.json` so `;` inside `SQL_CONNECTION` is never split by the shell, then deletes it)*. **Portal UI alternative:** Add the same 3 values under **App Service → Settings → Environment variables → + Add**.
4. **`wait_readiness.py` + `Invoke-RestMethod`** — Confirms `/api/orders` returns `101 Ready` / `102 Pending` from SQL and `/api/document` returns `orderdesk-document-ok` from Blob *(you can also open those URLs directly in your browser)*.

**Run this block in:** **Azure Cloud Shell (PowerShell)** *(works even from a brand-new Cloud Shell window — it clones/pulls the repo, moves into `~/azure-practical-training-3days-noida-2026/day-02`, loads your `grp01` env files, deploys `day-02/orderdesk-v3.zip`, saves the 3 App Settings, and verifies live SQL & Blob responses)*

> **Tip:** Right after `az webapp deploy` or `az webapp restart`, Linux `B1` containers take **~60–90 seconds** to cold-start — seeing a temporary `503` or timeout during the first minute is normal.

```powershell
# 1. Make sure repo exists locally and step into day-02/ (where orderdesk-v3.zip lives)
if (!(Test-Path "$HOME/azure-practical-training-3days-noida-2026")) {
    git clone https://github.com/atingupta2005/azure-practical-training-3days-noida-2026.git "$HOME/azure-practical-training-3days-noida-2026"
}
Set-Location "$HOME/azure-practical-training-3days-noida-2026/day-02"
git pull

# 2. Check you are in the right subscription (if you see multiple, switch to MSDN before loading env files)
az account list --query "[].{name:name,id:id,isDefault:isDefault}" -o table
az account set --subscription "MSDN"

# 3. Ensure your group's env files exist & load them (replace grp01 with grp02..grp04 for other groups)
if (!(Test-Path ../shared/env/learner-day01.ps1)) { Copy-Item ../shared/env/learner-day01.grp01.ps1 ../shared/env/learner-day01.ps1 }
if (!(Test-Path ../shared/env/learner-days-2-and-3.ps1)) { Copy-Item ../shared/env/learner-days-2-and-3.grp01.ps1 ../shared/env/learner-days-2-and-3.ps1 }
. ../shared/env/learner-day01.ps1
. ../shared/env/learner-days-2-and-3.ps1

# 4. Verify target and confirm orderdesk-v3.zip is present
../shared/env/Test-Day01Target.ps1
if (!(Test-Path ./orderdesk-v3.zip)) { throw 'orderdesk-v3.zip not found in day-02/' }

# 5. Deploy OrderDesk V3 zip and configure SQL/Blob App Settings safely via JSON
az webapp deploy -g $RG -n $App --src-path ./orderdesk-v3.zip --type zip
if ($LASTEXITCODE -ne 0) { throw 'Deploy failed; stop and consult trainer' }
$SqlConnection = "Server=tcp:$SqlServer.database.windows.net,1433;Database=$Db;Authentication=Active Directory Managed Identity;Encrypt=True;Connect Timeout=15"
$BlobUrl = "https://$Storage.blob.core.windows.net/$Container/proof.txt"
@{ SQL_CONNECTION = $SqlConnection; BLOB_URL = $BlobUrl; DATA_MODE = 'live' } | ConvertTo-Json | Set-Content -Path ./appsettings.tmp.json -Encoding utf8
az webapp config appsettings set -g $RG -n $App --settings "@appsettings.tmp.json" --output none
$setExit = $LASTEXITCODE
Remove-Item ./appsettings.tmp.json -ErrorAction SilentlyContinue
if ($setExit -ne 0) { throw 'App settings update failed; stop and consult trainer' }

# 6. Wait for restart and verify live SQL & Blob endpoints
python3 ../shared/testing/wait_readiness.py $AppUrl --phase data
if ($LASTEXITCODE -ne 0) { throw 'HOLD: integrated data readiness failed' }
Invoke-RestMethod "$AppUrl/api/orders"
Invoke-RestMethod "$AppUrl/api/document"
```

| Group | `$RG` | `$App` | `$SqlServer` / `$Db` | `$Storage` / `$Container` | `$AppUrl` |
|---|---|---|---|---|---|
| **Group 1 (`user01`–`05`)** | `grp01-rg` | `grp01-nd26-app` | `grp01-nd26-sql` / `orderdeskdb` | `grp01nd26st` / `orders-docs` | `https://grp01-nd26-app.azurewebsites.net` |
| **Group 2 (`user06`–`10`)** | `grp02-rg` | `grp02-nd26-app` | `grp02-nd26-sql` / `orderdeskdb` | `grp02nd26st` / `orders-docs` | `https://grp02-nd26-app.azurewebsites.net` |
| **Group 3 (`user11`–`15`)** | `grp03-rg` | `grp03-nd26-app` | `grp03-nd26-sql` / `orderdeskdb` | `grp03nd26st` / `orders-docs` | `https://grp03-nd26-app.azurewebsites.net` |
| **Group 4 (`user16`–`20`)** | `grp04-rg` | `grp04-nd26-app` | `grp04-nd26-sql` / `orderdeskdb` | `grp04nd26st` / `orders-docs` | `https://grp04-nd26-app.azurewebsites.net` |

<details>
<summary>Exact filled-in command example — Group 1 (`user01`)</summary>

> **Run in:** **Azure Cloud Shell (PowerShell)** *(self-contained — works from any directory)*

```powershell
# Replace grp01 with grp02, grp03, or grp04 for other groups
if (!(Test-Path "$HOME/azure-practical-training-3days-noida-2026")) {
    git clone https://github.com/atingupta2005/azure-practical-training-3days-noida-2026.git "$HOME/azure-practical-training-3days-noida-2026"
}
Set-Location "$HOME/azure-practical-training-3days-noida-2026/day-02"
git pull
az webapp deploy -g grp01-rg -n grp01-nd26-app --src-path ./orderdesk-v3.zip --type zip
if ($LASTEXITCODE -ne 0) { throw 'Deploy failed; stop and consult trainer' }
$SqlConnection = "Server=tcp:grp01-nd26-sql.database.windows.net,1433;Database=orderdeskdb;Authentication=Active Directory Managed Identity;Encrypt=True;Connect Timeout=15"
$BlobUrl = "https://grp01nd26st.blob.core.windows.net/orders-docs/proof.txt"
@{ SQL_CONNECTION = $SqlConnection; BLOB_URL = $BlobUrl; DATA_MODE = 'live' } | ConvertTo-Json | Set-Content -Path ./appsettings.tmp.json -Encoding utf8
az webapp config appsettings set -g grp01-rg -n grp01-nd26-app --settings "@appsettings.tmp.json" --output none
$setExit = $LASTEXITCODE
Remove-Item ./appsettings.tmp.json -ErrorAction SilentlyContinue
if ($setExit -ne 0) { throw 'App settings update failed; stop and consult trainer' }
python3 ../shared/testing/wait_readiness.py https://grp01-nd26-app.azurewebsites.net --phase data
if ($LASTEXITCODE -ne 0) { throw 'HOLD: integrated data readiness failed' }
Invoke-RestMethod "https://grp01-nd26-app.azurewebsites.net/api/orders"
Invoke-RestMethod "https://grp01-nd26-app.azurewebsites.net/api/document"
```

</details>

You should see orders `101` (`Ready`) and `102` (`Pending`), plus `orderdesk-document-ok` from `/api/document`.

> **If `/api/orders` keeps returning `HTTP 503` (while `/health` and `/api/document` return `200`):** the App's Managed Identity cannot read SQL yet. In **Azure Portal → `orderdeskdb` → Query editor**, sign in with **Microsoft Entra authentication** (the SQL Entra admin account) and run (Group 1 example):
>
> ```sql
> CREATE USER [grp01-nd26-app] FROM EXTERNAL PROVIDER;
> GRANT SELECT ON OBJECT::dbo.Orders TO [grp01-nd26-app];
> SELECT Id, Status FROM dbo.Orders;
> ```
>
> Then restart the app (`az webapp restart -g grp01-rg -n grp01-nd26-app`) and re-check `/api/orders`. *(`/api/config` returning `503` at this point is expected — it is fixed in `M06`.)*

![OrderDesk V3 Deploy and Data Verification](assets/m05-v3-deploy-output.png)

Open `$AppUrl/` (e.g., `https://grp01-nd26-app.azurewebsites.net/`) in your browser to see the live **OrderDesk V3 Dashboard** with status cards and order search/filter:

![OrderDesk V3 Live Dashboard](assets/orderdesk-v3-dashboard.png)

---

<a id="lab-m06"></a>

## M06 — Configuration and Secrets (60 min)

![M06 Configuration and Secrets](assets/m06-board.png)

> **What each student does in M06:**
> - **Member 4 (Active Lead):** Create `training-marker` in `grp0X-nd26-kv`, add `TRAINING_MARKER` Key Vault reference in App Service, then delete and restore it for the `503` test.
> - **Member 1 & 3 (Portal & Config Verifiers):** Watch **Environment variables** for the green resolved checkmark and check `$AppUrl/api/config` (`200` → `503` → `200`).
> - **Member 2 & 5 (Regression & Evidence):** Run `smoke.py $AppUrl` after restoration and record positive/negative/restored evidence.

- **What is Azure Key Vault?** A central encrypted vault for secrets, certificates, and connection strings so passwords never live in Git or plain Portal fields.
- **Why do we use `TRAINING_MARKER`?** `TRAINING_MARKER` is a deliberately non-secret **"configuration canary / readiness switch"** stored in Key Vault (`training-marker`). Using a safe dummy marker lets your team verify Managed Identity → Key Vault RBAC wiring end-to-end and test what happens when configuration breaks (`503` instead of running half-configured)—without risking real customer passwords or payment keys.
- **How `TRAINING_MARKER` + Key Vault Reference work (Step-by-Step):**
  1. You store a secret named `training-marker` (`training-only-marker`) inside `grp0X-nd26-kv`.
  2. In App Service (`grp0X-nd26-app`), you set `TRAINING_MARKER = @Microsoft.KeyVault(VaultName=grp01-nd26-kv;SecretName=training-marker)`.
  3. At startup, Azure App Service uses its **Managed Identity** (`Key Vault Secrets User` role) to fetch that secret and inject its value into `TRAINING_MARKER`.
  4. When you call `GET /api/config`, OrderDesk checks whether `TRAINING_MARKER` is non-empty: if present → returns **HTTP `200` (`{"configured":true}`)** without ever printing the secret value; if missing or unauthorized → returns **HTTP `503` (`{"configured":false}`)** so release readiness gates fail safely before corrupted traffic reaches users!

### 1. Store a secret in Key Vault and link it to App Service

> **Run in:** **Azure Portal** (Key Vault + App Service), then any browser to open `$AppUrl/api/config` *(if the Portal UI feels slow, jump straight to the **Optional CLI** block below — it uses JSON + restart and finishes in ~30 seconds)*  
> **Who does this:** **Member 4 (Active Lead)** creates `training-marker` and sets `TRAINING_MARKER`; **Members 1, 2, 3, 5** verify the green resolved checkmark and open `$AppUrl/api/config` in browser

1. In the **Azure Portal**, search for **Key vaults** and open your group's Key Vault (`$Vault`, e.g., `grp01-nd26-kv`).
2. In the left menu, click **Objects → Secrets** **(1)** → click **+ Generate/Import** **(2)**:
   - **Upload options:** `Manual`
   - **Name:** `training-marker`
   - **Secret value:** `training-only-marker`
   - Click **Create**.

![Azure Portal Key Vault Secrets](assets/portal-keyvault-secrets.png)

> **Screenshot guide:** **1** Open **Objects → Secrets** · **2** Click **+ Generate/Import** to create `training-marker`.

![Azure Portal Key Vault Create Secret](assets/portal-keyvault-create-secret.png)

> **Screenshot guide:** **1** Keep **Upload options = Manual** · **2** Enter **Name** = `training-marker` · **3** Enter **Secret value** = `training-only-marker` · **4** Click **Create**.

3. Now open **App Services** → your group's App Service (`$App`, e.g., `grp01-nd26-app`) → **Settings → Environment variables** **(1)** → **App settings** tab → click **+ Add** **(2)** to open the **Add/Edit application setting** panel:
   - Enter **Name:** `TRAINING_MARKER` **(1)**
   - Enter **Value:** `@Microsoft.KeyVault(VaultName=<your-vault>;SecretName=training-marker)` **(2)** *(e.g., for Group 1: `@Microsoft.KeyVault(VaultName=grp01-nd26-kv;SecretName=training-marker)`)*
   - Click **Apply** **(3)**, then click **Apply** at the bottom of the **App settings** list and **Confirm** to save and restart.

![Azure Portal App Service Environment Variables](assets/portal-appservice-envvars.png)

> **Screenshot guide:** **1** Open **Settings → Environment variables** · **2** Click **+ Add** · **3** Click **Apply** to save and restart the app.

![Azure Portal Add/Edit Application Setting](assets/portal-appservice-add-envvar.png)

> **Screenshot guide:** **1** Enter **Name** (`TRAINING_MARKER`) · **2** Enter **Value** (`@Microsoft.KeyVault(...)`) · **3** Click **Apply**.
4. Click **Refresh** on **Environment variables** and verify the **green resolved checkmark** next to `TRAINING_MARKER`, then open `$AppUrl/api/config` (e.g., `https://grp01-nd26-app.azurewebsites.net/api/config`) in your browser (it should return `{"configured":true}`).

<details>
<summary>Optional: Set Key Vault secret and reference using Azure CLI</summary>

> **Run in:** **Azure Cloud Shell (PowerShell)** inside `day-02/` *(no slow Portal UI required)*  
> **Why:** Creates the `training-marker` secret in Key Vault, wires `TRAINING_MARKER` as a Key Vault reference in App Service, restarts the app so the resolved secret is injected, and confirms `/api/config` returns `{"configured":true}`.

```powershell
../shared/env/Test-Day01Target.ps1
az keyvault secret set --vault-name $Vault --name training-marker --value 'training-only-marker' --output none
$Ref = "@Microsoft.KeyVault(VaultName=$Vault;SecretName=training-marker)"
@{ TRAINING_MARKER = $Ref } | ConvertTo-Json | Set-Content -Path ./kv.tmp.json -Encoding utf8
az webapp config appsettings set -g $RG -n $App --settings "@kv.tmp.json" --output none
Remove-Item ./kv.tmp.json -ErrorAction SilentlyContinue
az webapp restart -g $RG -n $App --output none
python3 ../shared/testing/wait_readiness.py $AppUrl --phase config
Invoke-RestMethod "$AppUrl/api/config"
```

</details>

> **Windows Tip:** For App Settings containing `;` (e.g., `VaultName=...;SecretName=...`), pass `--settings "@appsettings.json"` so `cmd.exe` does not split on `;`.

### 2. Test what happens when a required setting is missing

> **Run in:** **Azure Portal** (App Service → Environment variables), then any browser for `$AppUrl/api/config`  
> **Who does this:** **Member 4 (Active Lead)** deletes and restores `TRAINING_MARKER`; **All 5 members** refresh `$AppUrl/api/config` (`503` → `200`) and run `smoke.py`

Good QA means testing failure paths, too:
1. In the **Azure Portal**, open your group's **App Service** (`$App`, e.g., `grp01-nd26-app`) → **Settings → Environment variables**.
2. Delete **`TRAINING_MARKER`**, click **Apply**, and **Confirm** (this restarts the app).
3. Wait ~30–60 seconds and open `$AppUrl/api/config` (e.g., `https://grp01-nd26-app.azurewebsites.net/api/config`) in your browser (or Cloud Shell). You should see **`HTTP 503`** with `{"configured":false}`.
4. Immediately add **`TRAINING_MARKER`** back (`@Microsoft.KeyVault(VaultName=grp01-nd26-kv;SecretName=training-marker)` — replace `grp01` for your group), click **Apply**, and confirm `$AppUrl/api/config` returns **`HTTP 200`** with `{"configured":true}`.

![Missing Setting 503 and Recovery](assets/m06-config-503-recovery.png)

<details>
<summary>Optional: Automate the missing-config test and recovery in Azure Cloud Shell (PowerShell 7)</summary>

> **Run in:** **Azure Cloud Shell (PowerShell 7)** inside `day-02/`  
> **Why:** Temporarily deletes `TRAINING_MARKER` to prove the app fails safely (`HTTP 503`, `configured=false`), then restores it in `finally` and runs `smoke.py` to confirm full recovery.

```powershell
# Note: -SkipHttpErrorCheck requires PowerShell 7 (Azure Cloud Shell has it pre-installed).
$Ref = "@Microsoft.KeyVault(SecretUri=https://$Vault.vault.azure.net/secrets/training-marker/)"
try {
  ../shared/env/Test-Day01Target.ps1
  az webapp config appsettings delete -g $RG -n $App --setting-names TRAINING_MARKER --output none
  $seen = $false
  for ($i=0; $i -lt 24; $i++) {
    try {
      $response = Invoke-WebRequest "$AppUrl/api/config" -SkipHttpErrorCheck -MaximumRedirection 0 -TimeoutSec 10
      if ($response.StatusCode -eq 503) {
        $body = $response.Content | ConvertFrom-Json -ErrorAction Stop
        if ($body.configured -is [bool] -and $body.configured -eq $false) { $seen = $true; break }
      }
    } catch { Write-Host "Waiting for app restart..." }
    Start-Sleep 5
  }
  if (!$seen) { throw 'Expected 503 not observed' }
  Write-Host 'Missing configuration confirmed: HTTP 503, configured=false'
} finally {
  az webapp config appsettings set -g $RG -n $App --settings "TRAINING_MARKER=$Ref" --output none
}
python3 ../shared/testing/smoke.py $AppUrl
```

Expected output:
```text
Missing configuration confirmed: HTTP 503, configured=false
PASS: smoke checks passed for https://grp01-nd26-app.azurewebsites.net
```

</details>

---

<a id="lab-m07"></a>

## M07 — Terraform QA Provisioning (120 min)

![M07 Terraform](assets/m07-board.png)
![Terraform QA Provisioning Workflow](assets/terraform-flow.png)

> **Screenshot guide:** **1** Fill `learner.auto.tfvars` · **2** Run `terraform init` & `validate` · **3** Create `qa.tfplan` and run `check_plan.py` · **4** Run `terraform apply qa.tfplan` · **5** Verify `grp0X-nd26-qa` in Azure.

> **What each student does in M07:**
> - **Member 5 (Active Lead):** Copy `grp0X.tfvars.example` to `learner.auto.tfvars`, run `terraform init`, `plan`, `check_plan.py`, and `terraform apply`.
> - **Member 1 & 2 (Plan Reviewers):** Review `terraform show` output and verify subscription, region, RG, `B1` SKU, and `training-qa` tag before `apply`.
> - **Member 3 & 4 (Portal & Target Verifiers):** Verify the new QA App Service (`grp0X-nd26-qa`) and System-Assigned Identity in Azure Portal and run `Test-QATarget.ps1`.

So far we have been working on our Day 1 app. Now our team needs a **separate, isolated QA environment** so testing never breaks Day 1.

Instead of clicking through 15 Portal screens manually for every environment (`Dev`, `QA`, `UAT`, `Prod`), teams write **Infrastructure as Code (IaC)** using **Terraform**:
- **Root Config ([terraform/main.tf](terraform/main.tf)) & Reusable Module ([terraform/modules/qa/main.tf](terraform/modules/qa/main.tf)):** Declares the exact Azure resources (**Linux `B1` App Service Plan** + **Linux `.NET 10` App Service**) with enforced standards (`HTTPS Only = true`, `SystemAssigned` Managed Identity, and tag `environment = training-qa`).
- **Provider (`azurerm`):** Translates `.tf` declarations into Azure Resource Manager API calls using your active Cloud Shell or Guacamole Azure login.
- **Group Inputs (`grp01.tfvars.example`–`grp04.tfvars.example` → `learner.auto.tfvars`):** Supplies your group's `subscription_id`, `resource_group`, per-group `region`, and `qa_name` (`grp0X-nd26-qa`) without duplicating `.tf` code.
- **Command Flow (`init` → `validate` → `plan` → `check_plan.py` → `apply`):**
  1. `terraform init` downloads the Azure (`azurerm`) provider plugin locally.
  2. `terraform validate` checks HCL syntax and variable types offline before calling Azure.
  3. `terraform plan -out qa.tfplan` compares desired `.tf` code against Azure state and saves an exact binary execution plan (`Plan: 2 to add, 0 to change, 0 to destroy`).
  4. `check_plan.py` inspects the saved JSON plan and enforces 5 safety guards (approved subscription, RG, region, QA App name, and zero accidental deletions/modifications).
  5. `terraform apply qa.tfplan` provisions the approved resources and records their Azure resource IDs in `terraform.tfstate`.

> **Tip — Why are we using `learner-days-2-and-3.ps1` across Days 2 and 3?** Yesterday's Day 1 file (`learner-day01.ps1`) holds networking and Day 1 app names (`$RG`, `$App`), while `learner-days-2-and-3.ps1` holds your shared **Day 2 and Day 3** data, Key Vault, and QA targets (`$Storage`, `$SqlServer`, `$Vault`, `$QaApp`, `$QaUrl`) built today in `M05`–`M07` and tested tomorrow in `M09`–`M12`.

### 1. Prepare variables, validate, and create a plan

> **Run in:** **Azure Cloud Shell (PowerShell)** inside `~/azure-practical-training-3days-noida-2026/day-02/terraform/` *(or expand the **Bash** block below if using Apache Guacamole)*  
> **Who does this:** **Member 5 (Active Lead)** runs `terraform init`, `validate`, and `plan`; **Members 1–4** review `learner.auto.tfvars` and the plan output

1. Step into `day-02/terraform/` and copy your group's pre-filled file (`grp01.tfvars.example`–`grp04.tfvars.example`) to `learner.auto.tfvars`.
2. Populate `subscription_id` automatically from `az account show --query id -o tsv` (for Group 1: `resource_group = "grp01-rg"`, `region = "centralindia"`, `qa_name = "grp01-nd26-qa"`).
3. Run `terraform init` **(1)**, `terraform validate` **(2)**, and `terraform plan -out qa.tfplan` **(3)**:

![Terraform Init Validate Plan Output](assets/terraform-plan-output.png)

> **Screenshot guide:** **1** `terraform init` installs `azurerm` · **2** `terraform validate` confirms syntax · **3** `terraform plan` previews `2 to add` · **4** `check_plan.py` verifies the saved plan.

> **Run in:** **Azure Cloud Shell (PowerShell)** inside `day-02/terraform/`  
> **Why:** Generates `learner.auto.tfvars` with your subscription ID, downloads the `azurerm` provider (`init`), checks syntax (`validate`), and saves the previewed 2-resource plan (`qa.tfplan`) without creating anything yet.

```powershell
if (!$CourseRoot) { $CourseRoot = "$HOME/azure-practical-training-3days-noida-2026/day-02" }
Set-Location "$CourseRoot/terraform"
if (!(Test-Path learner.auto.tfvars)) { Copy-Item grp01.tfvars.example learner.auto.tfvars }   # Use grp01..grp04 for your group
$subId = az account show --query id -o tsv
if ($LASTEXITCODE -ne 0 -or [string]::IsNullOrWhiteSpace($subId)) { throw 'Azure context query failed' }
(Get-Content learner.auto.tfvars) -replace '<SUBSCRIPTION-ID>', $subId | Set-Content learner.auto.tfvars -Encoding utf8
Get-Content learner.auto.tfvars
terraform init
if ($LASTEXITCODE -ne 0) { throw 'Command failed; stop and consult trainer' }
terraform validate
if ($LASTEXITCODE -ne 0) { throw 'Command failed; stop and consult trainer' }
terraform plan -out qa.tfplan
if ($LASTEXITCODE -ne 0) { throw 'Command failed; stop and consult trainer' }
```

<details>
<summary>Alternative: Run M07 Step 1 in Apache Guacamole Linux Terminal (Bash)</summary>

```bash
cd ~/azure-practical-training-3days-noida-2026/day-02/terraform
[ -f learner.auto.tfvars ] || cp grp01.tfvars.example learner.auto.tfvars   # Use grp01..grp04
SUB_ID=$(az account show --query id -o tsv)
sed -i "s/<SUBSCRIPTION-ID>/${SUB_ID}/g" learner.auto.tfvars
cat learner.auto.tfvars
terraform init && terraform validate && terraform plan -out qa.tfplan
```

</details>

You should see `Plan: 2 to add, 0 to change, 0 to destroy` (one `azurerm_service_plan.qa` and one `azurerm_linux_web_app.qa`). Never commit `learner.auto.tfvars`, `qa.tfplan`, or `terraform.tfstate` to Git.

### 2. Review the saved plan and apply

> **Run in:** **Azure Cloud Shell (PowerShell)** inside `day-02/terraform/`, then return to `day-02/`  
> **Who does this:** **Member 5 (Active Lead)** runs `check_plan.py` and `terraform apply`; **Members 1–4** verify `grp0X-nd26-qa` and its Managed Identity in Azure Portal

Before applying, we pipe the saved plan JSON into `check_plan.py` to double-check that we are creating resources only in your assigned subscription, region, and QA resource group.

> **Run in:** **Azure Cloud Shell (PowerShell)** inside `day-02/terraform/`  
> **Why:** Inspects `qa.tfplan` and runs `check_plan.py` to verify only your assigned subscription, group RG, region, `B1` Linux SKU, and `training-qa` tag will be created (zero unintended deletes).

```powershell
terraform show -no-color qa.tfplan
if ($LASTEXITCODE -ne 0) { throw "Cannot inspect saved plan" }
$planJson = terraform show -json qa.tfplan
if ($LASTEXITCODE -ne 0) { throw 'Cannot read saved plan JSON' }
$targetRegion = if ($QaRegion) { $QaRegion } else { $Region }
try {
  $planJson | python3 ./check_plan.py --rg $QaRG --app $QaApp --region $targetRegion --subscription $Subscription
  if ($LASTEXITCODE -ne 0) { throw 'Plan rejected; trainer review required' }
} finally { Remove-Variable planJson -ErrorAction SilentlyContinue }
```

Expected guard output: `PASS: exact assigned plan and web app creates`. Once approved by your trainer, run `terraform apply qa.tfplan`, automatically save `qa_url` into `../shared/env/learner-days-2-and-3.ps1`, return to `day-02/`, and run `Test-QATarget.ps1`:

> **Run in:** **Azure Cloud Shell (PowerShell)** inside `day-02/terraform/` (the command returns you to `day-02/`)  
> **Why:** Creates `grp0X-nd26-qa` and its `B1` plan, saves the real `qa_url` into `learner-days-2-and-3.ps1`, and runs `Test-QATarget.ps1` to confirm the new QA app is ready for `M08`.

```powershell
terraform apply qa.tfplan
if ($LASTEXITCODE -ne 0) { throw 'Terraform apply failed; stop and consult trainer' }
$newQaUrl = terraform output -raw qa_url
$envFile = "$CourseRoot/../shared/env/learner-days-2-and-3.ps1"
(Get-Content $envFile) -replace 'PENDING_AFTER_M07', $newQaUrl | Set-Content $envFile -Encoding utf8
$QaUrl = $newQaUrl
Set-Location $CourseRoot
../shared/env/Test-QATarget.ps1
```

Expected output:
```text
Apply complete! Resources: 2 added, 0 changed, 0 destroyed.

Outputs:

qa_url = "https://grp01-nd26-qa.azurewebsites.net"
Verified QA target: grp01-rg / grp01-nd26-qa
```

> **Important before M08 Stage 4 (`Smoke`):** Terraform creates an empty `grp0X-nd26-qa` Web App (e.g., `grp01-nd26-qa`) with a new **System-Assigned Managed Identity**. Before Jenkins Stage 4 (`Smoke`) can verify live SQL, Blob, and Key Vault on `$QaUrl` (e.g., `https://grp01-nd26-qa.azurewebsites.net`), grant the **QA App's** Managed Identity `Storage Blob Data Reader` (e.g., `grp01nd26st`), `Key Vault Secrets User` (e.g., `grp01-nd26-kv`), and SQL `SELECT` (`dbo.Orders`), and copy `SQL_CONNECTION`, `BLOB_URL`, `DATA_MODE=live`, and `TRAINING_MARKER` App Settings onto `$QaApp` (`grp01-nd26-qa`; see [sql/03-app-access.template.sql](sql/03-app-access.template.sql)).

![Terraform Policy Guard and Apply Output](assets/m07-terraform-apply.png)

> **Bonus Concept — Terraform State & Drift Detection:** `terraform.tfstate` records every Azure resource ID Terraform owns. Once Terraform creates `grp0X-nd26-qa`, avoid changing its plan SKU or tags manually in the Portal—if manual changes happen ("drift"), run `terraform plan -refresh-only` to inspect differences before running `apply`.

---

<a id="lab-m08"></a>

## M08 — Jenkins CI/CD Quality Gate (120 min)

![M08 Jenkins CI/CD](assets/m08-board.png)
![Jenkins CI/CD Quality Gate Pipeline](assets/jenkins-pipeline-flow.png)

> **Screenshot guide:** **1** **Build** compiles `.NET 10` · **2** **Quality Gate** runs `smoke.py --stub` locally (stops if `FAIL_GATE=true`) · **3** **Deploy QA** packages zip + SHA256 and deploys · **4** **Smoke** verifies `$QA_URL`.

> **What each student does in M08:**
> - **Member 5 (Active Lead):** Update `Jenkinsfile` environment variables and trigger the passing build (`FAIL_GATE=false`) and negative gate (`FAIL_GATE=true`).
> - **Member 1 & 2 (Pipeline Observers):** Follow stage logs (`Build`, `Test and quality gate`, `Deploy QA`, `Smoke`) and confirm `Deploy QA` is skipped when `FAIL_GATE=true`.
> - **Member 3 & 4 (Artifact & QA Testers):** Verify archived `orderdesk-v3.zip` + SHA256 fingerprint and test `$QaUrl/health` & `$QaUrl/api/orders` in browser.

Now that our QA App Service exists, we want every code change to be built, tested, and verified automatically before it reaches QA.

### Core CI/CD Concepts Used in M08
- **What is a Smoke Test (`shared/testing/smoke.py`)?** Borrowed from hardware testing (*"power on the board and make sure no smoke comes out"*), a **smoke test** is a fast, automated sanity suite run right after build or deployment to prove the app starts and its core routes (`/health`, `/api/orders`, `/api/config`, `/api/document`) return valid HTTP codes and JSON schemas before running heavy UI or load tests.
- **What is `FAIL_GATE` and why do we use it?** Inside [jenkins/Jenkinsfile](jenkins/Jenkinsfile), `FAIL_GATE` is a boolean build parameter (`false` by default; `true` for a negative-control drill). When `FAIL_GATE=true`, Stage 2 passes `--force-fail` to `smoke.py` so the test fails on purpose. Running a negative test **proves** your pipeline's quality gate genuinely halts and skips **Deploy QA** rather than blindly shipping broken code!

### 1. Review and adapt the pipeline

> **Run in:** **GitHub Web Editor / VS Code** (or **Apache Guacamole** Bash) on [jenkins/Jenkinsfile](jenkins/Jenkinsfile)  
> **Who does this:** **Member 5 (Active Lead)** updates `Jenkinsfile` and pushes/saves; **Members 1–4** verify the 4 stages and Group `environment` values match `learner-days-2-and-3.ps1`

Open [jenkins/Jenkinsfile](jenkins/Jenkinsfile) and review how `disableConcurrentBuilds()` prevents two overlapping builds from colliding on port `5180` or `$QA_APP`. Update:
- `agent { label '...' }` to your assigned Jenkins agent label (for example, `'shared-jenkins'` or your group's agent label)
- `environment` values from `learner-days-2-and-3.ps1` (example for **Group 1**: `QA_RG = 'grp01-rg'`, `QA_APP = 'grp01-nd26-qa'`, `QA_URL = 'https://grp01-nd26-qa.azurewebsites.net'`)

Walk through what each of the **4 Jenkins stages** actually executes:
1. **Stage 1 — Build:** Cleans old outputs and runs `dotnet publish day-02/integrated-app/OrderDesk.csproj -c Release -o build-output` to compile the `.NET 10` binaries.
2. **Stage 2 — Test and quality gate:** Checks port `5180` is free, starts `OrderDesk.dll` locally in `DATA_MODE=stub` (`127.0.0.1:5180`), waits up to 30s for `/health`, and executes `python3 shared/testing/smoke.py http://127.0.0.1:5180 --stub` *(plus `--force-fail` if `FAIL_GATE=true`)*. Uses a `trap ... EXIT` cleanup handler so the local server always stops cleanly.
3. **Stage 3 — Deploy QA (runs only if Stage 2 passes):** Verifies active Azure subscription/tenant, confirms `QA_APP` hostname and `environment=training-qa` tag, packages `orderdesk-v3.zip`, writes `orderdesk-v3.sha256` + `release-evidence.txt` (`BUILD_NUMBER` + Git commit), and runs `az webapp deploy`.
4. **Stage 4 — Smoke:** Polls live `$QA_URL` with `smoke.py` up to 8 times (until Linux container restarts) to verify live SQL, Key Vault, and Blob integrations—archiving the ZIP, SHA256, and evidence file on success for **M12** traceability.

### 2. Run a passing build, then test the negative quality gate

> **Run in:** **Jenkins Web UI** (`https://azurelinuxvm.centralindia.cloudapp.azure.com/`, HTTP `:80` also preserved)  
> **Who does this:** **Member 5 (Active Lead)** triggers both builds; **Members 1–4** compare Stage View logs, SHA256 fingerprints, and verify `$QaUrl`

![Jenkins Stage View Pass vs Blocked](assets/jenkins-stage-view.png)

![Jenkins Live Stage View](assets/jenkins-stage-view-live.png)

![Jenkins Build Console Output](assets/jenkins-console-live.png)

> **Screenshot guide:** **1–4** Passing build (`FAIL_GATE=false`) completes **Build**, **Quality Gate**, **Deploy QA**, and **Smoke** · **5** Negative control (`FAIL_GATE=true`) fails at **Quality Gate**, so **Deploy QA** and **Smoke** are safely **SKIPPED**.

1. Trigger the **`orderdesk-qa-demo`** job first if you want a quick local quality-gate walkthrough (`FAIL_GATE=false` passes; `FAIL_GATE=true` stops at **Quality Gate** without touching Azure).
2. For your group's full Azure pipeline (**`orderdesk-qa-pipeline`** reading [jenkins/Jenkinsfile](jenkins/Jenkinsfile)), make sure the 5 `REPLACE` values and `agent { label '...' }` are filled in first, then trigger the pipeline with `FAIL_GATE = false` **(1–4)** and watch all four stages turn green.
3. Open the archived `orderdesk-v3.zip`, `orderdesk-v3.sha256`, and `release-evidence.txt` (contains `BUILD_NUMBER` and `COMMIT`).
4. Confirm `$QaUrl/health`, `$QaUrl/api/orders`, `$QaUrl/api/config`, and `$QaUrl/api/document` (e.g., `https://grp01-nd26-qa.azurewebsites.net/health`) all pass.
5. Now trigger the pipeline with `FAIL_GATE = true` **(5)** to simulate a broken build.
6. Verify **Test and quality gate** fails (`smoke.py --stub --force-fail`), **Deploy QA** and **Smoke** are **SKIPPED**, and your live `$QaUrl` stays on the previous known-good release.

---

## Scripts, SQL & Config Files Behind the Scenes

| File / Folder | How It Works |
|---|---|
| [sql/01-migrate.sql](sql/01-migrate.sql), [02-reset.sql](sql/02-reset.sql), [03-app-access.template.sql](sql/03-app-access.template.sql) | Idempotent table creation, deterministic QA row reset (`101 Ready`, `102 Pending`), and least-privilege Entra SQL permissions (`db_datareader`/`db_datawriter`). |
| [terraform/main.tf](terraform/main.tf), [modules/qa/main.tf](terraform/modules/qa/main.tf), [check_plan.py](terraform/check_plan.py) | Declares the isolated `B1` Linux QA App Service and enforces subscription, RG, region, and zero-destruction guards on `qa.tfplan` before `apply`. |
| [jenkins/Jenkinsfile](jenkins/Jenkinsfile) | Runs `dotnet publish`, local `stub` quality gate (`FAIL_GATE`), guarded Azure deployment with SHA256 artifact evidence, and live QA smoke retries. |
| [../shared/testing/](../shared/testing/README.md) & [../shared/env/](../shared/env/README.md) | `wait_readiness.py` (`--phase data` / `--phase config`), `smoke.py`, `Test-Day01Target.ps1`, `Test-QATarget.ps1`, and per-group `learner-days-2-and-3.grp01..04.ps1`. |

## End-of-Day Handoff

Keep your Day 2 Terraform state, `learner-days-2-and-3.ps1`, and Jenkins build number handy—**Day 3 picks up directly on this exact QA App Service (`$QaUrl`)**!
