# Day 1 — learner evidence sheet

Learner ID: ____ | Assigned environment: ____ | Date: ____

Record actual results and sanitized evidence references. Use PASS, FAIL, DEFERRED or FALLBACK. A recovered failure must retain the original failure and the separate retest result. Do not record passwords, tokens, secret values or raw configuration dumps. These checkpoints belong to the existing mandatory labs; no extra tasks are required.

| Module | Checkpoint | Expected evidence | Actual / reference / UTC | Status |
|---|---|---|---|---|
| M01 | CLI and Az contexts | Both match assigned subscription and tenant | | |
| M01 | NSG and merged tag | Assigned resource ID; lab=day01 | | |
| M01 | Cost review | Actual view or documented reporting delay | | |
| M02 | Practice VNet and QA subnet | Approved CIDRs; no overlap | | |
| M02 | DNS and baseline TCP/HTTP | Assigned private IP; TCP true; HTTP 200 | | |
| M02 | Injected deny | DNS resolves; fresh TCP fails | | |
| M02 | Recovery | Fresh TCP and HTTP pass; injected rule removed | | |
| M03 | Authorized and denied group reads | Assigned read succeeds; denied group exists; access restriction confirmed | | |
| M03 | Managed identity | Principal ID recorded; scoped role; HTTP 200 identity-ok | | |
| M04 | Modern V1/V2 artifacts | Both SHA256 match approved manifest | | |
| M04 | Modern V1 | Release v1 and expected orders | | |
| M04 | Modern V2 | Release v2 and expected orders | | |
| M04 | Modern rollback | Release v1 and expected orders | | |
| M04 | IIS V1 | Local and probe release v1 | | |
| M04 | IIS V2 | Local and probe release v2 | | |
| M04 | IIS rollback | Local and probe release v1 | | |

## Recovery record
| Module | Original symptom and UTC | Approved corrective action | Retest evidence and UTC | Final status |
|---|---|---|---|---|
| | | | | |

## Handoff
Outstanding/deferred checks: ____  Trainer review: ____  Next action: ____
