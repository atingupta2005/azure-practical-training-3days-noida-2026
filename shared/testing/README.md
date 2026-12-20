# Shared Testing Suite

Python API, browser UI, contract, and load test runners used across Days 2 and 3 (`M05`–`M12`).

| File | How It Works Behind the Scenes |
|---|---|
| `smoke.py` | Calls `/health`, `/api/orders`, `/api/config`, and `/api/document`, checks exact JSON status/schema using `order_contract.py`, and exits `0` (`PASS`) or non-zero (`FAIL`) so CI/CD gates automatically stop bad builds (`--stub` tests local `v3` in Stage 2; `--force-fail` simulates a broken gate for `FAIL_GATE=true`). |
| `wait_readiness.py` | Polls `/health`, `/api/orders`, `/api/document`, or `/api/config` (`--phase data` or `--phase config`) with bounded retries after `az webapp deploy` while the Linux App Service container restarts (~50–80s). |
| `ui.py` | Launches headless Chromium via **Playwright** (Microsoft's open-source browser automation library), enforces single-origin policy (no unexpected redirects), asserts `<h1>OrderDesk</h1>` is visible, clicks **View orders**, and validates `/api/orders` JSON in the browser network response. |
| `load.py` | Sends 20 sequential HTTP requests against `$QaUrl`, enforces zero errors (`error_pct = 0`), and calculates `mean_ms`, `max_ms`, and `observed_rps` against target SLOs. |
| `order_contract.py` | Strict JSON schema validator ensuring `/api/orders` returns exact integers `101` (`Ready`) and `102` (`Pending`) with zero unexpected null or type drift. |
| `target_policy.py` | Security safety guard that rejects non-HTTPS targets, blocks cross-origin redirects, and ensures load/UI scripts run only against approved lab hosts. |
| `test_order_contract.py` | 13 unit tests validating edge cases in `order_contract.py` (missing rows, duplicate IDs, wrong status, type mismatches). |
| `test_target_policy.py` | 5 unit tests validating HTTPS and host policy enforcement in `target_policy.py`. |
