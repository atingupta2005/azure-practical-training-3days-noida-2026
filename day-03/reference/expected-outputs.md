# Day 3 — Expected Outputs

Use these examples to verify your Day 3 test, monitoring, and assessment results.

| Check | Expected output |
|---|---|
| Baseline `smoke.py` | `PASS health, version, orders, config, document` |
| Browser UI checklist | `OrderDesk` / `Release: v3`, `#101 Ready` & `#102 Pending`, filter & CSV export, `Re-measure SLA` (`200`), `/api/orders/999` (`404`), and **View orders** link verified |
| Baseline `load.py` | `requests=20 errors=0 error_pct=0` (e.g., `mean_ms=228.9 max_ms=281.0 observed_rps=2.08`) |
| `Error` experiment | `/api/orders` returns `503` while `/health` stays `200` (`v3`); restore `LAB_DEFECT=false` and re-run `smoke.py` (`PASS`) |
| `Delay` experiment | Latency increases by ~1.2s compared to baseline, `errors=0`; restore `LAB_DELAY=false` and verify baseline latency returns |
| KQL investigation | Failed `503` request row, `operation_Id`, and correlated exception/trace in Application Insights |
| `Dependency` experiment | `/api/document` returns `503` while `/health` stays `200`; restore `BLOB_URL` to `proof.txt` and verify `orderdesk-document-ok` (`200`) |
| `M12` Assessment | Approved build/commit, passing regression (`smoke.py` + Browser UI check + `load.py`), root cause, fix/rollback, and **GO** or **HOLD** |
