# Day 3 — illustrative expected results (not live captures)
| Check | Expected |
|---|---|
| Baseline smoke | PASS health, version, orders, config, document |
| UI | PASS browser navigation and order data |
| Load baseline | requests=20 errors=0; latency varies |
| Error experiment | orders 503, health 200, restoration PASS |
| Delay experiment | higher request latency, no HTTP error expected |
| KQL | failed request row, operation ID, related exception if available |
| Dependency experiment | document 503, health 200, restoration PASS |
| Assessment | correct release, regression pass, evidence-backed GO or HOLD |
Example request row: `/api/orders`, 503, success=false, operation ID `example-001`. Example duration: baseline 180 ms, delay 1380 ms. These are invented teaching values, not service measurements. Sampling and ingestion can affect telemetry.
