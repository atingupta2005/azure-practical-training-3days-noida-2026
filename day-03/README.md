[Course Overview](../README.md) · [Day 1](../day-01/) · [Day 2](../day-02/) · [Day 3](../day-03/) · [Shared Tools](../shared/)

# Day 3 — QA, monitoring and release readiness
**7 hours | Four mandatory labs | Use the Day 2 QA application only**

## Start here

**Execution map:** Day 3: run commands from **day-03/**; Azure Portal Logs for KQL; same QA app, no new state. Do not modify the Day 1 app.
Retain your Terraform state and environment from Day 2, and open PowerShell 7 in **day-03/**. Do not create a new Terraform state or use the Day 1 app. Trainer supplies a known-good QA application, telemetry and the successful Jenkins build. Every required task has a checkpoint. The Python QA utilities validate the format of an HTTPS base origin (no path, query, credentials or nonstandard port); they do not independently verify learner ownership. Always use the URL verified by Test-QATarget.ps1; the Jenkins stub is restricted to its explicit loopback address. HTTP redirects are treated as failures by the API tests. Browser navigation checks the final origin, blocks off-origin routed requests and rejects routed HTTP redirects. Service workers are blocked in this simple test. These are test safeguards, not a substitute for network isolation. These checks do not replace the Azure target verification or network isolation. Optional activities are in `optional/day-03.md`.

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
Check the Application Insights resource ID and Jenkins build number from the handoff worksheet. Do not display tokens, settings or raw exception messages outside your isolated environment.

- [M09 – Testing](#lab-m09)
- [M10 – Monitoring](#lab-m10)
- [M11 – Security](#lab-m11)
- [M12 – Assessment](#lab-m12)

Use [expected outputs](reference/expected-outputs.md), [recovery](reference/recovery.md), [evidence sheet](reference/evidence.md) and [quick reference](reference/quick-reference.md). All commands below run at Day02_03 package root unless stated otherwise.

## At-a-glance execution checkpoints

Use this as a navigation aid during the existing four labs, not as an extra exercise.

| Module | Execution location | Evidence to retain | Stop / ask trainer when |
|---|---|---|---|
| M09 | PowerShell / Chromium | Smoke, UI and bounded load results | Any failed assertion; restore before M10 |
| M10 | Portal Logs / PowerShell | UTC window, operation ID, error/delay evidence and smoke | Wrong scope or failed restoration |
| M11 | Portal / PowerShell | Permission evidence, missing-path failure, restored smoke | Unexpected exposure or recovery failure |
| M12 | Jenkins / PowerShell / Portal | Approved artifact, regression, cause, fix and GO/HOLD | Missing or failed critical evidence |


<a id="lab-m09"></a>

## M09 — Azure testing and QA
**120 min module: 24 concept / 12 demo / 72 practical / 12 evidence.**

![Testing](assets/m09.png)

### 1. API and integration test (25 min)
API testing checks the response contract. Integration testing checks whether the real data dependencies respond correctly. Predict: can health pass while an orders test fails?
```powershell
Invoke-RestMethod "$QaUrl/health"
Invoke-RestMethod "$QaUrl/api/orders"
python ../shared/testing/smoke.py $QaUrl
if ($LASTEXITCODE -ne 0) { throw 'Smoke failed; investigate before continuing' }
```
Expected release v3, status ok, 101 Ready and 102 Pending; PASS for health, version, orders, config and document. The smoke script checks live cloud endpoints when run against QA, without reading secret values. A zero process exit code means all implemented assertions passed; a nonzero exit means at least one failed. For example, HTTP 200 with order 101 Pending is a failed business-data assertion. Read the failing endpoint and assertion before considering deployment changes. Record actual versus expected in evidence.

### 2. UI test (20 min)
```powershell
python ../shared/testing/ui.py $QaUrl
if ($LASTEXITCODE -ne 0) { throw 'Browser test failed; ask trainer' }
```
Playwright launches the prepared Chromium browser, validates heading, follows the View orders link and checks the returned order data. Expected PASS. This is a minimal browser navigation check: heading → link → expected data, not a complete application UI regression suite. An absent Chromium binary is an environment problem; an incorrect heading or order result is a test failure to investigate. If blocked, trainer can repair Chromium or demonstrate browser flow manually; record fallback, not automation success.

### 3. Short controlled load test (27 min, includes assistance)
```powershell
../shared/env/Test-QATarget.ps1
python ../shared/testing/load.py $QaUrl
if ($LASTEXITCODE -ne 0) { throw 'HOLD: load test failed; record, investigate and restore baseline before M10' }
```
Exactly 20 sequential requests with 250 ms pause and 5 s request timeout. It validates response content, not just HTTP status. Expected errors=0 on baseline. Mean/max latency and observed requests per second describe only this small experiment, not capacity or SLA. Do not increase concurrency or target other URLs. Record UTC time and results; trainer staggers requests if necessary. After any failure, trainer verifies the assigned target and known-good settings, then repeats smoke and the same bounded load test. Record the original failure and recovery separately; never substitute a successful rerun for the original result. Mean latency averages the observed request durations; maximum is the slowest observation; error rate is failed requests divided by attempted requests. Observed RPS describes the observed test, not proven system throughput.

<a id="lab-m10"></a>

## M10 — Monitoring and troubleshooting
**120 min: 24 concept / 12 demo / 72 practical / 12 evidence.**

![Telemetry](assets/m10.png)

### 1. Inspect baseline (15 min)
Open your Application Insights resource in Azure Portal; inspect Performance and Failures. In Azure Monitor > Metrics choose the assigned app or Insights resource; select requests, errors or response duration as appropriate. Confirm scope and time range. Record normal order latency and HTTP status. A metric is an aggregate; a log is event detail; an operation ID correlates records.

### 2. Error and slowness experiment (30 min)
The helper validates QA resource, confirms a healthy baseline, applies one reversible flag at a time, waits for evidence, restores settings in `finally`, and verifies regression. Do not interrupt the helper; if terminal/network fails, trainer must execute recovery.
```powershell
./scripts/Invoke-QAExperiment.ps1 -Scenario Error
./scripts/Invoke-QAExperiment.ps1 -Scenario Delay
```
Expected Error: orders endpoint 503 while health is OK with release v3, checked within the same observation loop. A startup 503 by itself is insufficient. Delay: approximately 1.2 seconds of added server delay; compare measured latency with baseline, not an exact absolute value. Both scenarios must restore the baseline. Record UTC experiment window and output. If no proof arrives within bounded wait, stop and review rather than retry indefinitely.

### 3. Investigate with KQL (27 min)
In Application Insights > Logs, execute blocks separately from `kql/queries.kql`. Use the assigned resource, time range, failed requests and operation ID. For the supplied Application Insights query: `requests` selects the table; `where timestamp > ago(30m)` restricts time; `where success == false` selects failed requests; `project` chooses fields for evidence; `summarize` aggregates rows (for example average duration and percentile). In workspace queries the equivalent columns differ; do not mix classic `operation_Id` with workspace `OperationId`. Compare a specific request and correlate only the assigned operation. The 30-minute window is a starting point, not an assumption that all evidence is present. If working in Log Analytics workspace instead, use `kql/workspace-queries.kql` and replace the resource ID and operation ID. Never query another learner's data. Locate a failed order request; correlate the operation ID with exception or trace evidence. Compare baseline and delay duration. Do not interpret sampled row count as total traffic. If ingestion is delayed, use the [synthetic telemetry fallback](reference/telemetry-fallback.md) and mark fallback. This is not proof that Azure ingestion works.

**Checkpoint:** explain symptom, evidence, root cause and recovery; run smoke to verify service restored.

```powershell
../shared/env/Test-QATarget.ps1
python ../shared/testing/smoke.py $QaUrl
if ($LASTEXITCODE -ne 0) { throw 'HOLD: monitoring experiment recovery not verified' }
```
Use the query outcome to support the cause. A `503` is an error symptom; the correlated exception or setting evidence supports diagnosis. A slow HTTP 200 requires comparing the same request and time window, not treating an arbitrary threshold as a production SLA.

<a id="lab-m11"></a>

## M11 — Security and resilience
**60 min: 12 concept / 6 demo / 36 practical / 6 evidence.**

![Resilience](assets/m11.png)

### 1. Permissions and exposure (16 min)
In assigned QA app and dependencies verify managed identity; storage container is private and app has scoped Blob Data Reader; Key Vault uses scoped Secrets User; SQL identity has SELECT only (trainer verifies database grants); App Service HTTPS Only is enabled. Review networking exposure against approved classroom access paths. Separate control-plane role assignments from data-plane permissions and SQL database grants; reading the resource configuration alone does not prove data access. Use the earlier successful tests as evidence of the assigned app’s actual permitted operation. Do not edit inherited role assignments or public access rules. Record findings, without tokens.

### 2. Reversible dependency failure (20 min)
```powershell
./scripts/Invoke-QAExperiment.ps1 -Scenario Dependency
```
The helper temporarily points the QA app at a deliberately missing synthetic Blob path, validates HTTP 503 from document endpoint and healthy process, restores the known-good URL and runs smoke. No deletion of actual data or service shutdown. If recovery fails, HOLD and call trainer. Explain why process health is insufficient to approve a release.

<a id="lab-m12"></a>

## M12 — End-to-end assessment
**120 minutes: 12 briefing / 12 guided demo of evidence format / 84 learner practical / 12 final review.**

![Release gate](assets/m12.png)

The trainer supplies an assigned QA app and an undisclosed reversible fault. Use earlier guides; no extra technologies or advanced exercises.

| Task | Minutes | Marks | Evidence |
|---|---:|---:|---|
| Deploy known-good release using assigned Jenkins job | 18 | 20 | Build number and artifact/release |
| Run API, UI and integration regression | 16 | 20 | Actual test results |
| Investigate trainer-injected defect | 22 | 25 | Symptom, log/setting evidence, root cause |
| Fix or roll back as appropriate | 16 | 20 | Change evidence and restored service |
| Verify release readiness | 12 | 15 | Regression, safety and GO/HOLD |

Trainer introduces fault **after** initial successful regression. Keep the build number, commit and archived artifact SHA256/fingerprint from M08 or this approved build. A v3 release marker is not a unique build ID; use build records for traceability. If rollback selected, verify the exact approved artifact and restore relevant settings separately, since redeployment does not reset configuration. Do not inspect other learners' environment. Restore known-good settings or artifact with trainer approval. A successful deployment is not sufficient. Run smoke/UI again; record final decision. Before declaring GO, QA reviews actual release marker plus build/commit evidence, exact order data, configuration and document checks, browser results, security review and successful restoration. If any critical evidence is missing, record HOLD and the next required action. GO requires passing regression, correct version and security checks. Passing score proposed 70/100, but critical safety or recovery failure always means HOLD.

## End-of-course resource handoff
Keep state and artifacts until trainer approves cleanup. Trainer inventories owned RGs and databases, verifies no shared resources, restores flags, deallocates or deletes only approved training resources and reviews cost. Do not run unattended destroy commands. Submit evidence without passwords or raw secrets.

## Quick troubleshooting during the existing lab checkpoints

These are decision aids, not additional exercises. Record the first failure, corrective action and actual recovered result.

| Module | Symptom | First action | Recovery evidence |
|---|---|---|---|
| M09 | HTTP 200 but test fails | Read failing assertion, compare actual order records and rerun only after repair. | Smoke, UI and bounded load results. |
| M10 | Telemetry missing or wrong operation | Verify scope, time range and operation ID; use labeled synthetic fallback if delayed. | Correlated evidence and restored baseline. |
| M11 | Process healthy but document fails | Inspect assigned dependency path; restore original setting and verify full regression. | Document and smoke PASS. |
| M12 | Deployment succeeded but evidence missing | Record HOLD; verify artifact/build, configuration and regression before GO. | Complete release and recovery evidence. |

## Command interpretation reference

Use during the existing demonstrations or when a command is unclear. Do not execute these abbreviated examples as separate commands; use the complete blocks above.

| Module | Command or control | Why it is used | Evidence / limitation |
|---|---|---|---|
| M09 | `python .../smoke.py $QaUrl` | Checks health, release, orders, configuration and document endpoints. | Zero exit code only when all implemented checks pass. |
| M09 | `python .../ui.py $QaUrl` / `load.py` | Browser navigation versus a bounded sequential API experiment. | Correct order data; zero load errors; not a capacity benchmark. |
| M10 | `where` / `project` / `summarize` | Filters rows, selects evidence fields and aggregates telemetry. | Correct resource, UTC window and operation ID. |
| M11 | `Invoke-QAExperiment.ps1 -Scenario Dependency` | Temporarily changes assigned synthetic blob path and attempts restoration. | Expected 503 then full regression PASS; HOLD if restoration fails. |
| M12 | `smoke.py` and `ui.py` | Repeat previously used checks after approved fix or rollback. | Correct artifact/build evidence and all required regression results. |

Use the updated [learner evidence sheet](reference/evidence.md) during the existing checkpoints. Record original failures and recovered retests separately; fallback is not live completion.
