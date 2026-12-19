# Learner recovery guide

Use only assigned resources. Stop and contact trainer if the recovery allowance is exhausted.

| Symptom | Check first | Safe recovery |
|---|---|---|
| Blob 403 | account/container and learner identity | trainer verifies role propagation and network |
| SQL query fails | database name and Entra user | trainer checks firewall, user and schema; do not alter server-wide access |
| Health 200, orders 503 | SQL path | trainer checks app identity database user and SELECT |
| Document 503 | Blob path | verify proof.txt and container reader grant |
| Config 503 | reference status | restore exact training-marker reference from M06; wait for restart |
| Terraform init fails | network/provider availability | use approved cached provider only if trainer prepared it |
| Apply fails | state and actual resources | trainer reconciles partial apply before new plan; never delete state |
| Jenkins fails | first failed stage | preserve previous successful artifact; verify assigned target before rerun |

Do not destroy resources at Day 2 completion. Day 3 depends on QA app, data, telemetry and last known-good artifact.
