# Shared Testing Suite

Python verification, UI, load, and contract tests used in M05–M12.

| File | Purpose |
|---|---|
| `smoke.py` | End-to-end API, data, and configuration smoke test |
| `wait_readiness.py` | Polls `/health` until the deployed app is ready |
| `ui.py` | Playwright browser UI verification test |
| `load.py` | Bounded 20-request load test reporting latency and RPS |
| `order_contract.py` | Shared order JSON payload contract validator |
| `target_policy.py` | Validates target URLs against allowed HTTPS training hosts |
| `test_order_contract.py` | Unit tests for `order_contract.py` |
| `test_target_policy.py` | Unit tests for `target_policy.py` |
