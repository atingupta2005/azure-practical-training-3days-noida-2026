# Day 3 quick reference

## Test & QA Commands (`day-03/`)
- `../shared/env/Test-QATarget.ps1` — verify `$QaUrl` targets Day 2 QA (`grp0X-nd26-qa`), never Day 1.
- `python ../shared/testing/smoke.py $QaUrl` — verify `/health` (`v3`), `/api/orders` (`101 Ready`, `102 Pending`), `/api/config` (`configured=true`), and `/api/document` (`orderdesk-document-ok`).
- `python ../shared/testing/ui.py $QaUrl` — headless Chromium test checking `<h1>OrderDesk</h1>` and clicking **View orders** → `/api/orders`.
- `python ../shared/testing/load.py $QaUrl` — 20 bounded sequential requests (`errors=0`, `mean_ms`, `max_ms`, `observed_rps`).
- `./scripts/Invoke-QAExperiment.ps1 -Scenario Error` | `Delay` | `Dependency` — pass **one** scenario name at a time.

## KQL Cheat Sheet (`grp0X-ai → Monitoring → Logs`)
- **All recent requests:** `requests | where timestamp > ago(30m) | project timestamp, name, resultCode, success, duration, operation_Id | order by timestamp desc`
- **Failed 503 requests:** `requests | where timestamp > ago(30m) | where success == false | project timestamp, name, resultCode, operation_Id`
- **Latency comparison (`Delay`):** `requests | where timestamp > ago(30m) | summarize count(), avg(duration), percentile(duration,95) by name`
- **Exception correlation:** `exceptions | where operation_Id == "<operation_Id>" | project timestamp, type, outerMessage`

## M12 GO / HOLD Gate Rules
- **GO:** Correct `release` (`v3`), `smoke.py` + `ui.py` + `load.py` (`errors=0`) all pass **after** final fix/rollback, and security audits (`HTTPS Only`, private Blob, Key Vault RBAC) pass.
- **HOLD:** Any `503` on `/api/*`, failing UI check, missing Key Vault config, or unrecovered fault (`70/100` passing minimum; any critical recovery/security failure is an automatic **HOLD**).
