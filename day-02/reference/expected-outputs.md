# Day 2 — Expected Outputs

Use these examples to check whether your commands worked as expected. Never record secret values, state files, or access tokens.

| Check | Expected output | If something looks wrong |
|---|---|---|
| Blob list | `proof.txt` | Check container name and `Storage Blob Data Contributor` role |
| SQL reset | `101 Ready` and `102 Pending` | Confirm you are in your assigned database and rerun `02-reset.sql` |
| `GET /api/orders` | `[{"id":101,"status":"Ready"},{"id":102,"status":"Pending"}]` | Check App Service Managed Identity SQL grant and firewall |
| `GET /api/document` | `{"document":"orderdesk-document-ok"}` | Check `BLOB_URL` and `Storage Blob Data Reader` role |
| `GET /api/config` | HTTP `200`, `{"configured":true}` | Check Key Vault reference status in Azure Portal |
| Remove `TRAINING_MARKER` | HTTP `503`, `{"configured":false}` | Wait ~30–60s for App Service restart, then check again |
| Restore `TRAINING_MARKER` | HTTP `200`, `{"configured":true}` | Wait for restart and run `smoke.py` |
| `terraform plan` | `Plan: 2 to add, 0 to change, 0 to destroy` | Stop and review if any unexpected delete/change appears |
| `check_plan.py` | `PASS: exact assigned plan and web app creates` | Fix mismatched subscription, region, RG, or app name |
| Jenkins positive run | Build, Test and quality gate, Deploy QA, and Smoke all green | Inspect the first failed stage log |
| Jenkins negative gate | Test stage fails; Deploy QA and Smoke are skipped | Confirm no deployment ran when `FAIL_GATE=true` |
