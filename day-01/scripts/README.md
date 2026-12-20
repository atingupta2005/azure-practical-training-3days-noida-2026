# Day 1 Scripts

PowerShell helpers for Day 1 setup, preflight checks, and App Service verification.

| File | How It Works Behind the Scenes |
|---|---|
| `learner-env.template.ps1` | Legacy template (prefer loading pre-filled [../../shared/env/learner-day01.grp01.ps1](../../shared/env/learner-day01.grp01.ps1)–`grp04` directly). |
| `preflight.ps1` | Confirms `az` CLI and `Az` PowerShell context match your assigned group subscription and tenant before making changes in `M01`. |
| `Test-OrderDeskRelease.ps1` | Polls `$AppUrl/health` up to `16` times (~80s) for Linux container startup, then verifies `$AppUrl/api/orders` contains `101` & `102` (`v1` / `v2` release checks in `M04`). |
