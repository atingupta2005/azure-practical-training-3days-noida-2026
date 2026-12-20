# Day 3 recovery

| Symptom | First Check | Recovery Action |
|---|---|---|
| **Baseline `smoke.py` fails** | Verify `$QaUrl` with `../shared/env/Test-QATarget.ps1` | Confirm Day 2 `orderdesk-v3.zip`, `SQL` seeded (`101 Ready`, `102 Pending`), `proof.txt` in `orders-docs`, and resolved Key Vault `TRAINING_MARKER`. |
| **Playwright / Chromium missing locally** | Network or local Python check | Run `ui.py $QaUrl` from your Dedicated Windows VM (`user01-vm`–`user20-vm` via Bastion) or ask your trainer; record fallback in `evidence.md`. |
| **No telemetry in App Insights** | Check `Time range` = `Last 30 minutes` & `APPLICATIONINSIGHTS_CONNECTION_STRING` | Send 5–10 requests to `$QaUrl/api/orders`, wait 2–3 minutes for ingestion; if blocked, use [telemetry-fallback.md](telemetry-fallback.md) and mark it as fallback. |
| **Experiment interrupted mid-run** | Check QA App Service **Environment variables** | Remove or reset `LAB_DEFECT`, `LAB_DELAY`, and restore valid `BLOB_URL` (`https://$Storage.blob.core.windows.net/$Container/proof.txt`): `az webapp config appsettings set -g $QaRG -n $QaApp --settings LAB_DEFECT=false LAB_DELAY=false "BLOB_URL=https://$Storage.blob.core.windows.net/$Container/proof.txt" -o none` |
| **503 after setting restore** | Wait ~60s for Linux container restart | Re-run `python ../shared/testing/smoke.py $QaUrl` and verify SQL/Storage Managed Identity grants (`Storage Blob Data Reader`, SQL `db_datareader`). |
| **Wrong `/health` version** | Check `$QaUrl/health` & Jenkins build | Redeploy known-good `orderdesk-v3.zip` to `$QaApp` AND separately check App Settings (ZIP deployment does not reset App Settings). |
| **Load test errors (`errors > 0`)** | Check `mean_ms` & App Insights **Failures** | Do not increase concurrency; inspect failing status codes, restore healthy baseline, and re-run `load.py $QaUrl`. |

Always record the original failure evidence before restoring, and never delete Azure resources until your trainer confirms.
