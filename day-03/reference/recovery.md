# Day 3 recovery
| Symptom | Action |
|---|---|
| Baseline smoke fails | Do not inject fault. Confirm Day 2 release, assigned URL, SQL rows, private Blob and resolved reference. |
| Browser missing | Trainer repairs Playwright/Chromium; manual fallback recorded separately. |
| No telemetry | Confirm assigned Insights resource, time range and protected connection string; generate baseline traffic, allow ingestion; use sanitized rehearsal sample if blocked. |
| Experiment interrupted | Trainer verifies QA target then restores LAB_DEFECT=false, LAB_DELAY=false and BLOB_URL from approved worksheet. Never reset other settings. Wait and run smoke/UI. |
| 503 after restore | Check restart, dependency grants, SQL rows, Blob path and configuration. HOLD until regression passes. |
| Wrong version | Re-deploy last verified artifact only on own QA app; configuration may also need separate restoration. |
| Load errors | Stop additional traffic; inspect response and latency; do not increase concurrency. |
Always keep original failure evidence and mark fallback. Do not delete resources until trainer confirms.
