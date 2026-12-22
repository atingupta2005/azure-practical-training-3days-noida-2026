# Day 3 Advanced Practice (Optional)

On request, use an isolated clone or existing sanitized telemetry only. Do not run extra load or alter shared production/class resources.

## A09: Diagnose an Assertion Failure
- Compare an intentionally incorrect `/api/orders` response fixture (for example `id=101, status="Pending"`) against `shared/testing/order_contract.py`.
- Explain why `smoke.py` catches business-data regressions that `/health` (`200 OK`) completely misses.

## A10: End-to-End KQL Correlation & Latency Percentiles
In **Application Insights → Logs**, run a `p95` latency comparison before and during the `Delay` window:
```kusto
requests
| where timestamp > ago(2h)
| summarize count(), avg_ms=avg(duration), p95_ms=percentile(duration, 95) by bin(timestamp, 5m), resultCode
| order by timestamp desc
```
Correlate one failing `operation_Id` across `requests`, `exceptions`, and `traces` and identify any missing evidence.

## A11: Dependency vs Process Health Triage
- Compare `/health` (`200`) vs `/api/document` (`503`) during a missing `BLOB_URL` simulation.
- Explain why readiness/dependency probes belong in smoke tests while liveness probes stay lightweight.

## A12: Peer-Review Two Mock Release Candidates
- Compare `release-evidence.txt`, `smoke.py`, Browser UI check, and `load.py` outputs from two candidate builds and write a 3-bullet **GO** or **HOLD** justification.
