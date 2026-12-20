# Day 2 Jenkins CI/CD

Declarative pipeline definition for `M08`.

| File | How It Works Behind the Scenes |
|---|---|
| `Jenkinsfile` | 4-stage pipeline: **(1) Build** compiles `OrderDesk.csproj` (`.NET 10`); **(2) Test & Quality Gate** starts `OrderDesk.dll` locally in `stub` mode (`127.0.0.1:5180`) and runs `smoke.py` (passes `--force-fail` when `FAIL_GATE=true` to stop bad deploys); **(3) Deploy QA** verifies subscription/tenant/hostname/`training-qa` tag, packages `orderdesk-v3.zip` + SHA256 + `release-evidence.txt`, and runs `az webapp deploy`; **(4) Smoke** polls live `$QA_URL` until `smoke.py` passes. |
