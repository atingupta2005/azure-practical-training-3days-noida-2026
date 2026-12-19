[Course Overview](../README.md) · [Day 1](../day-01/) · [Day 2](../day-02/) · [Day 3](../day-03/) · [Shared Tools](../shared/)

# Day 2 — Data, configuration and automation

**7 hours | Four mandatory labs | OrderDesk V3**

## Start here

**Execution map:** Day 2: use the same PowerShell 7 package root; SQL editor only for database scripts; Terraform in its private directory; Jenkins UI for job runs; return to root before testing.
Extract your own copy of the ZIP into a private working directory. Open PowerShell 7 in the **day-02** directory (the directory containing `day-02`, `day-03` and `05_Source_Code`). The trainer supplies filled copies of both templates, without passwords. Do not reuse another learner’s Terraform state. Day 1 app must be healthy at V1 before starting; trainer retains its rollback ZIP. Day 2 changes only the modern application, not IIS.

```powershell
$CourseRoot = (Get-Location).Path
. ../shared/env/learner-day01.ps1
. ../shared/env/learner-day23.ps1
foreach ($name in @('Subscription','Tenant','RG','App','AppUrl','Storage','Container','SqlServer','Db','Vault','QaRG','QaApp','QaUrl','Region')) {
    $value = Get-Variable -Name $name -ValueOnly -ErrorAction Stop
    if ([string]::IsNullOrWhiteSpace($value) -or $value -eq 'REPLACE') { throw "Missing assigned value: $name" }
}
if ($QaRG -eq $RG -or $QaApp -eq $App) { throw 'QA assignment must differ from Day 1' }
az account set --subscription $Subscription
if ($LASTEXITCODE -ne 0) { throw 'Cannot select subscription' }
$ctx = az account show -o json | ConvertFrom-Json
if ($LASTEXITCODE -ne 0 -or $ctx.id -ne $Subscription -or $ctx.tenantId -ne $Tenant) { throw 'Wrong Azure context' }
```

**Checkpoint:** trainer checks unique RG, app URL, storage, SQL DB, vault and QA RG. `$QaUrl` may be `PENDING_AFTER_M07` only before the new QA application exists. Do not guess a hostname. Verify `az version`, `terraform version`, `git --version`, `python --version`. The trainer builds and supplies `integrated-app/orderdesk-v3.zip` before class; source is supplied, compiled ZIP is not. Never run against production. All code blocks use PowerShell 7 unless labeled SQL or Jenkins. Run all blocks from the package root except Terraform; return with `Set-Location $CourseRoot` after M07.

## At-a-glance execution checkpoints

Use this as a navigation aid during the existing four labs, not as an extra exercise.

| Module | Execution location | Evidence to retain | Stop / ask trainer when |
|---|---|---|---|
| M05 | PowerShell / SQL query editor | proof.txt; seeded orders; live document and order responses | Wrong data store or readiness HOLD |
| M06 | PowerShell / Portal | Configured true, expected 503, restored full regression | Reference unresolved or recovery incomplete |
| M07 | Private Terraform directory → root | Saved plan review, assigned QA URL and identity, private state | Unexpected plan action or target mismatch |
| M08 | Assigned Jenkins job | Successful build/commit/hash; failed test and skipped deploy | Port collision, incorrect target or failed smoke |


## Before starting: safety and inputs

Run `../shared/env/Test-QATarget.ps1` only after M07 has created the QA app; for M05/M06 run `../shared/env/Test-Day01Target.ps1` and verify data resource ownership against the trainer worksheet in Portal. Confirm every worksheet field is filled, including the actual Day 1 hostname and assigned QA app name/RG. A pending QA hostname is resolved only after the guarded M07 apply. Do not use a fallback from another learner. Do not print application settings or tokens.

## Route through the day
- [M05 Storage and databases](#lab-m05)
- [M06 Configuration and secrets](#lab-m06)
- [M07 Terraform](#lab-m07)
- [M08 Jenkins CI/CD](#lab-m08)

See [expected outputs](reference/expected-outputs.md) for illustrative evidence and [recovery guide](reference/recovery.md) for targeted fixes. The four labs are mandatory. Optional work is separate. Record evidence in [evidence.md](reference/evidence.md); never capture tokens or secrets.


<a id="lab-m05"></a>

# M05 | Storage and databases (120 min module)

![Architecture board](assets/m05-board.png)

Use dedicated training SQL database and private Blob container. Trainer supplies $RG, $App, $AppUrl, $Storage, $Container, $SqlServer, $Db. Run from source root in PowerShell 7. Never use production data.
### 1. Upload a document (18 min)
```powershell
../shared/env/Test-Day01Target.ps1
# Confirm assigned Storage/container and SQL server/database against the trainer worksheet before writing.
az storage blob upload --account-name $Storage --container-name $Container --name proof.txt --file ./sql/proof.txt --auth-mode login --overwrite true
if ($LASTEXITCODE -ne 0) { throw 'Command failed; stop and consult trainer' }
az storage blob list --account-name $Storage --container-name $Container --auth-mode login --query '[].name' -o table
if ($LASTEXITCODE -ne 0) { throw 'Command failed; stop and consult trainer' }
```
`--account-name` and `--container-name` select the assigned data store; `--name` is the destination blob name and `--file` is the local source file. `--overwrite true` replaces only the designated synthetic proof object, never another learner’s file. Login uses your Entra identity, not storage keys. Expected proof.txt; if 403, check data-plane role and firewall with trainer.
### 2. Apply migration and reset (24 min)
Open Azure SQL database > Query editor, sign in with assigned Entra user. Confirm server/database match your worksheet. In the query editor, run `SELECT DB_NAME() AS CurrentDatabase;` and compare with your assigned `$Db` before executing either script. Run 01-migrate.sql, then 02-reset.sql from SQL folder. Migration creates schema only if absent; reset replaces only dedicated lab Orders data. Expect 101 Ready and 102 Pending. Change status of 101 using `UPDATE dbo.Orders SET Status='Pending' WHERE Id=101;` then rerun reset and verify.
### 3. Deploy integrated version and validate (30 min)
Trainer grants web app identity SQL SELECT and Blob Data Reader before this step. Check `Get-FileHash ./integrated-app/orderdesk-v3.zip -Algorithm SHA256` against the approved artifact manifest. Stop if missing or different. Deploy prepared orderdesk-v3.zip and set non-secret configuration:
```powershell
../shared/env/Test-Day01Target.ps1
az webapp deploy -g $RG -n $App --src-path ./integrated-app/orderdesk-v3.zip --type zip
if ($LASTEXITCODE -ne 0) { throw 'Command failed; stop and consult trainer' }
$SqlConnection = "Server=tcp:$SqlServer.database.windows.net,1433;Database=$Db;Authentication=Active Directory Managed Identity;Encrypt=True;Connect Timeout=15"
$BlobUrl = "https://$Storage.blob.core.windows.net/$Container/proof.txt"
az webapp config appsettings set -g $RG -n $App --settings "SQL_CONNECTION=$SqlConnection" "BLOB_URL=$BlobUrl" "DATA_MODE=live" --output none
if ($LASTEXITCODE -ne 0) { throw 'Command failed; stop and consult trainer' }
# M05 does not require TRAINING_MARKER yet; verify data only.
python ../shared/testing/wait_readiness.py $AppUrl --phase data
if ($LASTEXITCODE -ne 0) { throw 'HOLD: integrated data readiness failed' }
Invoke-RestMethod "$AppUrl/api/orders"
Invoke-RestMethod "$AppUrl/api/document"
```
The read-only readiness helper retries health, V3 version, exact seeded rows and document content up to eight times with bounded per-request timeouts. It does not require the Key Vault marker until M06. After PASS, inspect the actual response. Expected two seeded orders and orderdesk-document-ok. If 503 check identity grants, SQL firewall, DB/schema and blob path. Trainer supplies known-good integrated app if provisioning fails. Retain resources.

**Completion:** Show the evidence to trainer; record PASS / needs assistance. Retain only assigned resources. No optional tasks in this guide.


---

<a id="lab-m06"></a>

# M06 | Configuration and secrets (60 min module)

![Architecture board](assets/m06-board.png)

Use Day 1 app now running integrated V3. From the package root, keep the same PowerShell session and variables. Trainer provides dedicated RBAC vault $Vault and grants app identity Key Vault Secrets User. Use only a dummy marker, never a real credential.
### 1. Set training secret and reference (20 min)
```powershell
../shared/env/Test-Day01Target.ps1
az keyvault secret set --vault-name $Vault --name training-marker --value 'training-only-marker' --output none
if ($LASTEXITCODE -ne 0) { throw 'Command failed; stop and consult trainer' }
$Ref = "@Microsoft.KeyVault(SecretUri=https://$Vault.vault.azure.net/secrets/training-marker/)"
az webapp config appsettings set -g $RG -n $App --settings "TRAINING_MARKER=$Ref" --output none
if ($LASTEXITCODE -ne 0) { throw 'Command failed; stop and consult trainer' }
python ../shared/testing/wait_readiness.py $AppUrl --phase config
if ($LASTEXITCODE -ne 0) { throw 'HOLD: Key Vault reference readiness failed' }
Invoke-RestMethod "$AppUrl/api/config"
```
Reference resolves via app managed identity; endpoint returns only configured=true. Check portal reference resolution status, never display secret. If unresolved check role propagation and network.
### 2. Missing config test and recovery (16 min)
```powershell
try {
  ../shared/env/Test-Day01Target.ps1
  az webapp config appsettings delete -g $RG -n $App --setting-names TRAINING_MARKER --output none
  if ($LASTEXITCODE -ne 0) { throw 'Removal failed' }
  # Wait for restart and confirm 503 before restoration; no secret values.
  $seen = $false
  for ($i=0; $i -lt 24; $i++) {
    try {
      $response = Invoke-WebRequest "$AppUrl/api/config" -SkipHttpErrorCheck -MaximumRedirection 0 -TimeoutSec 10
      # A platform startup 503 is not proof of this intentional configuration failure.
      if ($response.StatusCode -eq 503) {
        $body = $response.Content | ConvertFrom-Json -ErrorAction Stop
        if ($body.configured -is [bool] -and $body.configured -eq $false) { $seen = $true; break }
      }
    } catch { Write-Host "Waiting for app restart" }
    Start-Sleep 5
  }
  if (!$seen) { throw 'Expected 503 not observed' }
  Write-Host 'Missing configuration confirmed: HTTP 503, configured=false'
} finally {
  ../shared/env/Test-Day01Target.ps1
  az webapp config appsettings set -g $RG -n $App --settings "TRAINING_MARKER=$Ref" --output none
  if ($LASTEXITCODE -ne 0) { throw 'RESTORE FAILED: stop and call trainer' }
}
```
The `try` block removes only the training setting and records the expected 503; `finally` attempts to restore the reference even if the negative check throws. A forced termination or failed restore still requires trainer intervention. Expected 503 when absent, 200 configured=true after restart/recovery. Wait for app restart between checks. After restoration, use the bounded checkpoint below. If it fails, stop and ask the trainer; do not continue to M07.

```powershell
$restored = $false
for ($i=0; $i -lt 12; $i++) {
  try {
    $r = Invoke-RestMethod "$AppUrl/api/config" -TimeoutSec 8
    if ($r.configured -eq $true) { $restored = $true; break }
  } catch { Write-Host "Waiting for configuration recovery" }
  Start-Sleep 5
}
if (!$restored) { throw "HOLD: configuration recovery not verified" }
python ../shared/testing/smoke.py $AppUrl
if ($LASTEXITCODE -ne 0) { throw "HOLD: integrated regression failed" }
```

Preserve reference for QA app. Evidence: positive, negative, restored.

**Completion:** Show the evidence to trainer; record PASS / needs assistance. Retain only assigned resources. No optional tasks in this guide.


---

<a id="lab-m07"></a>

# M07 | Terraform (120 min module)

![Architecture board](assets/m07-board.png)

Provision separate QA web app and plan in learner QA RG; SQL, storage and vault remain precreated dedicated dependencies. Use a unique local working directory/state per learner, never share state. Trainer verifies quota, Linux .NET 10 and B1 availability.
### 1. Inspect and plan (24 min)
```powershell
Set-Location "$CourseRoot/terraform"
if (!(Test-Path learner.auto.tfvars)) { Copy-Item learner.auto.tfvars.example learner.auto.tfvars }
# If the private package generator supplied the file, inspect its four populated values; otherwise edit from the trainer worksheet.
# Review actual file, not the example. Never commit it, state or saved plans.
Get-Content learner.auto.tfvars
az account show --query "{subscription:id,tenant:tenantId}" -o table
if ($LASTEXITCODE -ne 0) { throw "Azure context query failed" }
# Compare with your assigned IDs and confirm tfvars subscription and RG before init.
terraform init
if ($LASTEXITCODE -ne 0) { throw 'Command failed; stop and consult trainer' }
terraform validate
if ($LASTEXITCODE -ne 0) { throw 'Command failed; stop and consult trainer' }
terraform plan -out=qa.tfplan
if ($LASTEXITCODE -ne 0) { throw 'Command failed; stop and consult trainer' }
```
Init downloads the approved provider; validate checks configuration syntax and consistency, not Azure capacity. `-out=qa.tfplan` saves the reviewed plan. The plan is not a deployment. Compare the provider subscription and assigned variables before continuing. Never upload the plan or state to a shared Git repository. Expect one service plan and one web app. Stop on unexpected deletion or wrong RG.
### 2. Apply and verify (28 min)
```powershell
terraform show -no-color qa.tfplan
if ($LASTEXITCODE -ne 0) { throw "Cannot inspect saved plan" }
# Inspect JSON in memory; do not save or share it.
$planJson = terraform show -json qa.tfplan
if ($LASTEXITCODE -ne 0) { throw 'Cannot read saved plan JSON' }
try {
  $planJson | python ./check_plan.py --rg $QaRG --app $QaApp --region $Region --subscription $Subscription
  if ($LASTEXITCODE -ne 0) { throw 'Plan rejected; trainer review required' }
} finally { Remove-Variable planJson }
# STOP: trainer independently confirms exact subscription, region and reviewed changes.
# Compare service plan link and runtime in the human-readable plan as well.
terraform apply qa.tfplan
if ($LASTEXITCODE -ne 0) { throw 'Command failed; stop and consult trainer' }
$actualQaUrl = terraform output -raw qa_url
if ($LASTEXITCODE -ne 0) { throw 'Cannot read QA endpoint from Terraform' }
$qaResource = az webapp show -g $QaRG -n $QaApp -o json | ConvertFrom-Json
if ($LASTEXITCODE -ne 0) { throw 'Assigned QA resource unavailable' }
$expectedQaId = "/subscriptions/$Subscription/resourceGroups/$QaRG/providers/Microsoft.Web/sites/$QaApp"
$actualContext = az account show -o json | ConvertFrom-Json
if ($LASTEXITCODE -ne 0 -or $actualContext.id -ne $Subscription -or $actualContext.tenantId -ne $Tenant) { throw 'Wrong Azure context' }
if ($qaResource.id -ne $expectedQaId -or $qaResource.tags.environment -ne 'training-qa' -or !$qaResource.identity.principalId -or !$qaResource.httpsOnly -or !$qaResource.defaultHostName) { throw 'HOLD: unexpected QA resource, tag, identity or HTTPS configuration' }
if ($actualQaUrl -ne "https://$($qaResource.defaultHostName)") { throw 'HOLD: Terraform output differs from assigned Azure resource' }
if ($QaUrl -ne 'PENDING_AFTER_M07' -and $actualQaUrl -ne $QaUrl) { throw 'HOLD: QA hostname differs from approved worksheet' }
$actualQaUrl
terraform state list
if ($LASTEXITCODE -ne 0) { throw "Cannot inspect state" }
```
`terraform show -no-color` produces a readable plan; `terraform show -json` supplies structured data to the guard. The guard checks the saved plan subscription input, required resource names, group, region, B1 Linux configuration and managed identity but does not replace trainer review. `terraform apply qa.tfplan` uses that saved plan rather than calculating a different plan. `terraform output -raw qa_url` returns the assigned endpoint; `terraform state list` lists managed addresses, not proof that the application is deployed. Verify QA app identity and HTTPS-only in portal. Record URL, unique QA app and RG. If apply times out inspect state and portal before retry; do not recreate blindly.
### 3. QA checkpoint (20 min)
Return to the package root using `Set-Location $CourseRoot`. If `$QaUrl` was `PENDING_AFTER_M07`, have the trainer approve the verified `$actualQaUrl` from the exact assigned resource and replace only the pending `$QaUrl` value in `../shared/env/learner-day23.ps1` and the private handoff worksheet. Do not change `$QaRG` or `$QaApp` to bypass a mismatch. Reload `. ../shared/env/learner-day23.ps1` and run `../shared/env/Test-QATarget.ps1`. Stop if it fails. The actual default hostname is returned by the provider; it need not be a guessed `appname.azurewebsites.net`.

Trainer completes QA identity SQL SELECT, Blob Data Reader, Key Vault Secrets User, app settings and telemetry using the environment setup guide and the verified exact QA URL. Learner verifies settings names/reference status without exposing values. No app deployment until M08. If blocked, trainer may supply a separately approved learner-specific fallback QA app and updated assignment; record fallback, not successful Terraform. Keep state private and retain resources. The QA URL must be finalized before configuring dependencies, Jenkins, testing or Day 3.

**Completion:** Show the evidence to trainer; record PASS / needs assistance. Retain only assigned resources. No optional tasks in this guide.


---

<a id="lab-m08"></a>

# M08 | Jenkins CI/CD (120 min module)

![Architecture board](assets/m08-board.png)

Use a dedicated prepared Jenkins job and trainer-assigned unique agent label with .NET 10 SDK, Python, zip, curl, sha256sum, Git, Azure CLI and scoped deployment identity already authenticated. The agent must be an isolated VM/container with a private Azure CLI context and one executor (or otherwise have independently proven port/process isolation). A unique label alone does not ensure isolation. The pipeline first checks that TCP port 5180 is free on the assigned agent; failure is a HOLD, not permission to kill another process. The local port 5180 is intentionally fixed; no two jobs may share its network namespace concurrently. The Git repository root is `Day02_03` (it contains `05_Source_Code`). Do not push the full master package, filled worksheets, artifacts or Terraform state. Trainer restricts job edit and deploy permissions.
### 1. Adapt pipeline (20 min)
Open jenkins/Jenkinsfile. Replace QA_RG, QA_APP, QA_URL with your assigned values and replace `REPLACE_WITH_ASSIGNED_AGENT_LABEL` with the trainer-approved label. Review `git status --short` and the staged file list; confirm only approved training source/Jenkinsfile changes are staged. Commit and push to your own training branch. Explain Build -> Test and quality gate -> Deploy QA -> Smoke. Do not change credentials. Set `QA_SUBSCRIPTION` to the assigned subscription ID and `QA_TENANT` to the assigned tenant ID. Trainer must review the branch and target before the first run.
### 2. Successful pipeline (32 min)
Run Build with Parameters, FAIL_GATE=false. Inspect stage output, build artifact and smoke results. Build publishes .NET code; test starts local stub app and validates API before deployment. Deployment packages published files. Cloud smoke checks actual cloud SQL, Blob, config and version. The agent builds published files, runs a local stub with no cloud data dependencies, then deploys a ZIP only if the test exits zero. A successful build archives the deployment ZIP, hash and commit/build identifiers; use the archived artifact rather than a stale workspace file. Read the first failed stage before investigating later symptoms. Expected all stages green; record build number, commit, archived ZIP SHA256, fingerprint and endpoint results. The successful build archives `orderdesk-v3.zip`, `orderdesk-v3.sha256` and `release-evidence.txt`. Re-run `python ../shared/testing/smoke.py $QaUrl` from the package root and confirm PASS. Retain the exact successful build artifact for Day 3.
### 3. Negative quality gate (20 min)
Before starting the negative build, capture a timestamped baseline from the package root:
```powershell
../shared/env/Test-QATarget.ps1
python ../shared/testing/smoke.py $QaUrl
if ($LASTEXITCODE -ne 0) { throw "HOLD: baseline failed before negative gate" }
```
Record this result with the successful build number. Run FAIL_GATE=true. Expected test exits nonzero, deployment and smoke stages skipped. Record failed build number and console/stage evidence showing the Deploy QA and Smoke stages were skipped. Confirm no successful artifact was archived for the rejected build. After the rejected build, rerun the same target check and smoke commands above and retain the second result. Compare QA health and full smoke before/after; release unchanged alone does not prove deployment was skipped. Retain successful build fingerprint and SHA256. Restore false and rerun if needed. If Azure deployment fails, inspect authentication, app target and deployment log with trainer. Never grant broad access to fix a job. Retain last successful build and artifact.

**Completion:** Show the evidence to trainer; record PASS / needs assistance. Retain only assigned resources. No optional tasks in this guide.


## Handoff to Day 3
Keep QA URL, last successful Jenkins build number, V3 artifact, assigned dependencies and private Terraform state. Do not destroy or reset resources after M08. Trainer confirms telemetry arrives before Day 3.

### Test target policy (supporting reference)
The shared Python test client validates base URLs and rejects HTTP redirects. The Jenkins stub uses only `http://127.0.0.1:5180`; cloud checks use the assigned HTTPS origin. An origin-policy failure means HOLD: correct the assigned URL, do not weaken the policy. Run the existing Azure target verification first.

## Quick troubleshooting during the existing lab checkpoints

These are decision aids, not additional exercises. Record the first failure, corrective action and actual recovered result.

| Module | Symptom | First action | Recovery evidence |
|---|---|---|---|
| M05 | Health passes but orders/document fail | Check SQL grants, database and seeded rows separately from Blob path, content and access. | Two expected rows and correct document. |
| M06 | Reference does not resolve | Confirm assigned vault, managed identity and reference status; restore reference and wait. | configured=true and full smoke PASS. |
| M07 | Plan rejected or apply interrupted | Check subscription input, group, region and state before retry; never delete state blindly. | Reviewed plan, assigned QA URL and state evidence. |
| M08 | Test fails or port occupied | Inspect first failed stage; ask trainer for isolated agent; never kill another process. | Successful artifact and separate skipped-deploy evidence. |

## Command interpretation reference

Use during the existing demonstrations or when a command is unclear. Do not execute these abbreviated examples as separate commands; use the complete blocks above.

| Module | Command or control | Why it is used | Evidence / limitation |
|---|---|---|---|
| M05 | `az storage blob upload --auth-mode login` | Uses signed-in Entra identity rather than a storage account key. | proof.txt in assigned container; app document response verified. |
| M05 | `01-migrate.sql` then `02-reset.sql` | First establishes schema; second restores deterministic test data. | 101 Ready and 102 Pending in assigned database. |
| M06 | `az keyvault secret set` / `az webapp config appsettings set` | Stores dummy marker and configures a reference rather than a literal value. | configured=true; intentional missing setting fails, restoration passes. |
| M07 | `terraform init` / `terraform validate` | Initializes provider and checks configuration consistency. | Success does not prove Azure permissions or quota. |
| M07 | `terraform plan -out=qa.tfplan` / `terraform apply qa.tfplan` | Saves planned changes and applies that reviewed plan. | Expected two resources on fresh plan; no unapproved modifications. |
| M08 | `FAIL_GATE=false` / `FAIL_GATE=true` | Jenkins parameter chooses normal or intentionally failed test. | Separate build records; failed build skips deployment. |

Use the updated [learner evidence sheet](reference/evidence.md) during the existing checkpoints. Record original failures and recovered retests separately; fallback is not live completion.
