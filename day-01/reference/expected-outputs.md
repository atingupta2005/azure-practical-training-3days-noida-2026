# Expected outputs — illustrative only

Do not copy these as evidence. Record actual results. Names and IPs depend on your assigned environment.

| Task | Example result | Interpretation / next action |
|---|---|---|
| CLI context | subscription and tenant match assignment | Stop on mismatch |
| NSG resource ID | /subscriptions/.../resourceGroups/.../providers/Microsoft.Network/networkSecurityGroups/... | Confirm expected group |
| PowerShell tags | lab : day01 | Refresh Portal to compare |
| VNet create | provisioningState: Succeeded | Inspect assigned subnet |
| DNS | orderdesk.example.internal → 10.20.2.4 | Compare with assigned target IP |
| TCP baseline | TcpTestSucceeded : True | Proceed to HTTP |
| TCP after deny | TcpTestSucceeded : False | DNS should still resolve; remove injected deny |
| TCP after recovery | TcpTestSucceeded : True | HTTP should return 200 |
| RBAC negative | AuthorizationFailed or not found | Trainer confirms group exists and access is absent |
| Blob proof | HTTP 200; identity-ok | Never record token |
| Modern health | status: ok; release: v1 | Check business endpoint too |
| Modern orders | id 101 Ready; id 102 Pending | Both should be readable |
| Legacy HTML | Release: v1 | Check remote probe as well |

For V2 expect release v2, and after rollback expect v1. Costs may be delayed or unavailable at learner scope.
