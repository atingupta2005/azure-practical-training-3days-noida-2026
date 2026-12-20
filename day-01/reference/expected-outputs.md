# Day 1 — Expected Outputs

Use these examples to check whether your commands worked as expected. Always record your own real outputs (names and IPs will match your assigned environment).

| Task | Expected output | What to do next |
|---|---|---|
| CLI context | Subscription and tenant match `learner-day01.grp0X.ps1` | Stop if either ID differs |
| NSG resource ID | `/subscriptions/.../resourceGroups/.../providers/Microsoft.Network/networkSecurityGroups/...` | Verify it is in your assigned `$RG` |
| PowerShell tags | `lab : day01` (alongside `purpose : training`) | Refresh the Tags blade in Azure Portal |
| VNet create | `provisioningState: Succeeded` | Inspect the created `practice` & `qa-lab` subnets |
| Private DNS | `grp0X-iis.training.internal` → target private IP (e.g. `10.40.11.4`) | Compare with your IIS VM private IP |
| Probe TCP baseline | `TcpTestSucceeded : True` | Continue to HTTP check (`200`) |
| Probe TCP during deny | `TcpTestSucceeded : False` (DNS still resolves) | Remove only `deny-probe-http` to recover |
| Probe TCP after recovery | `TcpTestSucceeded : True` and HTTP `200` | Record all three states |
| RBAC negative test | `AuthorizationFailed` when creating a resource in `$DeniedRG` | Confirms you cannot modify other teams' groups (`Reader` only) |
| Managed Identity Blob read | HTTP `200` and `identity-ok` | Never print or save the bearer token |
| App Service `/health` | `{"status":"ok","release":"v1"}` (then `v2`, then `v1`) | Poll `/health` while container restarts (50–80s) |
| App Service `/api/orders` | `[{"id":101,"status":"Ready"},{"id":102,"status":"Pending"}]` | Confirm both orders appear |
| Legacy IIS HTML | `Release: v1` (then `v2`, then `v1`) | Verify both locally and from the Client Test VM |
