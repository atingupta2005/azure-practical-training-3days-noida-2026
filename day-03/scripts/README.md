# Day 3 Scripts

Optional PowerShell helper for reversible fault and latency experiments (`day-03/README.md` uses the Azure Portal UI directly for `M10` & `M11`).

| File | How It Works Behind the Scenes |
|---|---|
| `Invoke-QAExperiment.ps1` | Validates baseline with `Test-QATarget.ps1` + `smoke.py`, flips a single setting (`LAB_DEFECT=true` for `Error`, `LAB_DELAY=true` for `Delay`, or temporary `BLOB_URL` change for `Dependency`), waits up to 2 min for `HTTP 503` / `~1.2s` delay so Application Insights records telemetry, and automatically restores the healthy setting in its `finally` block. |
