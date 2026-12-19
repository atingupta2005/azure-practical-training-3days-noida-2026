# Day 3 — Expected Outputs

Use these examples to verify your Day 3 test, monitoring, and assessment results.

| Check | Expected output |
|---|---|
| Baseline `smoke.py` | `PASS health, version, orders, config, document` |
| Browser `ui.py` | `PASS` (heading, View orders link, and order rows verified) |
| Baseline `load.py` | `requests=20 errors=0 error_pct=0` (e.g., `mean_ms=228.9 max_ms=281.0 observed_rps=2.08`) |
| `Error` experiment | `/api/orders` returns `503` while `/health` stays `200` (`v3`), then auto-restores and passes `smoke.py` |
| `Delay` experiment | Latency increases by ~1.2s compared to baseline, `errors=0`, then auto-restores |
| KQL investigation | Failed `503` request row, `operation_Id`, and correlated exception/trace in Application Insights |
| `Dependency` experiment | `/api/document` returns `503` while `/health` stays `200`, then auto-restores and passes `smoke.py` |
| `M12` Assessment | Approved build/commit, passing regression (`smoke.py` + `ui.py`), root cause, fix/rollback, and **GO** or **HOLD** |
