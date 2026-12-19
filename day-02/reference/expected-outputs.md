# Expected outputs — illustrative, not live captures

| Check | Expected evidence | If different |
|---|---|---|
| Blob list | proof.txt | Verify container and data-plane permission |
| SQL reset | 101 Ready; 102 Pending | Confirm database and rerun reset only in assigned DB |
| GET /api/orders | [{"id":101,"status":"Ready"},{"id":102,"status":"Pending"}] | Inspect SQL identity/schema/network |
| GET /api/document | {"document":"orderdesk-document-ok"} (newline may differ) | Check exact blob path and reader role |
| GET /api/config | HTTP 200, {"configured":true} | Check reference status in portal |
| Remove marker | HTTP 503, {"configured":false} | Wait for restart then repeat |
| Restore marker | HTTP 200, configured=true | Stop if reference unresolved |
| Fresh Terraform plan | Plan: 2 to add, 0 to change, 0 to destroy | Stop and review unexpected changes |
| Terraform output | Assigned HTTPS QA URL | Verify name and state |
| Jenkins positive | Build, Test and quality gate, Deploy QA, Smoke green | Inspect first failed stage |
| Jenkins negative | Test fails, downstream stages skipped | Stop if deploy ran |

Record only status, resource names and test results. Never capture secret values, state files or access tokens.
