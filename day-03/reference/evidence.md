# Day 3 — Group & Learner Evidence Sheet

Group (`grp01`–`grp04`): ____ | Active Lead / Member IDs: ____ | Date: ____

Record actual results and sanitized evidence references. Use PASS, FAIL, DEFERRED or FALLBACK. A recovered failure must retain the original failure and the separate retest result. Do not record passwords, tokens, secret values or raw configuration dumps. These checkpoints belong to the existing mandatory labs; no extra tasks are required.

| Module | Checkpoint | Expected evidence | Actual / reference / UTC | Status |
|---|---|---|---|---|
| M09 | API/integration | Smoke PASS; expected orders/config/document | | |
| M09 | UI | Browser navigation and expected data PASS | | |
| M09 | Bounded load | 20 requests; zero errors; measured latency and RPS | | |
| M10 | Baseline | Assigned scope and UTC window; normal requests | | |
| M10 | Error experiment | 503 and correlated operation evidence | | |
| M10 | Delay experiment | 200 and increased latency compared with baseline | | |
| M10 | Recovery | Full smoke PASS; flags restored | | |
| M11 | Permission and exposure | Scoped access and HTTPS review | | |
| M11 | Dependency experiment | Health 200; document 503; restore and smoke PASS | | |
| M12 | Deployment | Approved build, commit, artifact hash | | |
| M12 | Initial regression | API/UI/integration PASS before fault | | |
| M12 | Diagnosis | Symptom, evidence and root cause | | |
| M12 | Fix or rollback | Approved action; settings restored | | |
| M12 | Final regression and decision | Smoke/UI PASS; security/recovery evidence; GO or HOLD | | |

## Recovery record
| Module | Original symptom and UTC | Approved corrective action | Retest evidence and UTC | Final status |
|---|---|---|---|---|
| | | | | |

## Handoff
Outstanding/deferred checks: ____  Trainer review: ____  Next action: ____

## Incident and release worksheet
Build / commit / SHA256: ____
Symptom / scope / UTC window: ____
Evidence / root cause: ____
Approved fix or rollback: ____
Final regression evidence: ____
GO/HOLD and reason: ____
