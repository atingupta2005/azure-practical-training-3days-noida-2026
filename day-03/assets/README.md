# Day 3 Assets

Module diagrams, Portal monitoring/security captures, and test outputs used in the Day 3 lab guide (`M09`–`M12`, 19 PNGs).

| File | Purpose |
|---|---|
| `m09-baseline-preflight.png` | Day 3 baseline check (`Test-QATarget.ps1`, `playwright`, `smoke.py $QaUrl`) |
| `m09.png` | Module 9 (API, UI, integration & load testing) workflow diagram |
| `m09-testing-outputs.png` | Annotated terminal outputs of `smoke.py`, `ui.py`, and 20-request `load.py` (`M09`) |
| `m09-ui-browser-check.png` | Headless Chromium UI check breakdown (`OrderDesk` → `View orders` → JSON) (`M09`) |
| `m10.png` | Module 10 (Application Insights & KQL troubleshooting) workflow diagram |
| `portal-appinsights-failures.png` | Annotated `grp01-ai` Application Insights **Failures** blade (`M10`) |
| `portal-appinsights-performance.png` | Annotated `grp01-ai` Application Insights **Performance** blade (`M10`) |
| `m10-experiments-output.png` | Output of `Invoke-QAExperiment.ps1 -Scenario Error` and `-Scenario Delay` (`M10`) |
| `portal-appinsights-logs.png` | Annotated `grp01-ai` Application Insights **Logs (KQL)** editor (`M10`) |
| `m10-kql-results.png` | Annotated KQL query results showing `503` correlation by `operation_Id` (`M10`) |
| `m10-kql-query-examples.png` | KQL `requests`, `avg`/`p95` latency, and `exceptions` correlation output (`M10`) |
| `m11.png` | Module 11 (Security & dependency resilience) workflow diagram |
| `portal-appservice-https.png` | Annotated App Service **Configuration** (`HTTPS only` + `TLS 1.2`) (`M11`) |
| `portal-storage-containers.png` | Annotated Storage Account **Containers** (`Private` access level) (`M11`) |
| `portal-storage-iam.png` | Annotated `grp01nd26st` **Access Control (IAM)** (`Storage Blob Data Reader`) (`M11`) |
| `m11-dependency-fault.png` | Output of `Invoke-QAExperiment.ps1 -Scenario Dependency` (`200 /health` vs `503 /api/document`) (`M11`) |
| `m12.png` | Module 12 (End-to-end release assessment) workflow diagram |
| `m12-release-decision.png` | Annotated Module 12 End-to-End Release Assessment & **GO / HOLD** Decision Flow |
| `m12-triage-verification.png` | M12 triage → App Setting fix → `smoke.py` + `ui.py` regression → **GO** output (`M12`) |
