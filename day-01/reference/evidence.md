# Day 1 — Group & Learner Evidence Sheet

Group (`grp01`–`grp04`): ____ | Active Lead / Member IDs: ____ | Date: ____

Record your actual results (`PASS`, `FAIL`, `DEFERRED`, or `FALLBACK`). Never paste passwords, tokens, or secret values.

| Module | Checkpoint | Expected evidence | Actual / reference / UTC | Status |
|---|---|---|---|---|
| M01 | Azure Portal & CLI context | Subscription (`MSDN`) and tenant match group assignment | | |
| M01 | NSG and merged tag | `grp0X-<user>-nsg` created; `lab=day01` + `purpose=training` tags | | |
| M02 | Practice VNet and `qa-lab` subnet | `grp0X-<user>-vnet` with non-overlapping CIDRs (`10.50.1.0/24`, `10.50.2.0/24`) | | |
| M02 | DNS and baseline TCP/HTTP | `grp0X-iis.training.internal` → private IP; TCP `True`; HTTP `200` | | |
| M02 | Injected deny (`priority 100`) | DNS resolves; fresh TCP port 80 fails (`False` / Denied in Network Watcher) | | |
| M02 | Recovery | `deny-probe-http` deleted; fresh TCP and HTTP `200` pass | | |
| M03 | Group RBAC isolation | `Contributor` on own `$RG`; write blocked (`AuthorizationFailed`) on `$DeniedRG` | | |
| M03 | Managed identity | Principal ID recorded; `Storage Blob Data Reader` assigned; HTTP `200` `identity-ok` | | |
| M04 | Modern App Service V1 / V2 / Rollback | `/health` (`v1` → `v2` → `v1`) and `/api/orders` (`101 Ready`, `102 Pending`) | | |
| M04 | Legacy IIS V1 / V2 / Rollback | `Default.aspx` shows `Release: v1` → `v2` → `v1` on `grp0X-iis` | | |

## Recovery Record
| Module | Original symptom and UTC | Action taken | Retest evidence and UTC | Final status |
|---|---|---|---|---|
| | | | | |

## End-of-Day Handoff
Both App Service and IIS back on `v1`: ____ | Outstanding checks: ____ | Trainer review: ____
