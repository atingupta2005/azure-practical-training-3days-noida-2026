# Day 2 optional practice — after mandatory completion
Use assigned resources only. No additional provisioning.

## O05: read-only SQL filter
In own database Query editor execute `SELECT Id, Status FROM dbo.Orders WHERE Status='Ready';`. Expect one row, 101. Explain why no rows are modified.

## O06: reference status
App Service > environment variables: inspect the TRAINING_MARKER reference status. Do not expose the secret. Explain the difference between a reference and its resolved value.

## O07: read-only state review
From own Terraform directory run `terraform state list`. Compare the addresses with the module source; do not export state. Expected two resources, unless trainer supplied a fallback. Return to package root.

## O08: compare two builds
Open successful and deliberately failed build logs. Compare completed stages and duration; identify the first failed stage. No rerun required.

## O08 (Bonus): Verify SHA256 Checksum Locally
After downloading or building `orderdesk-v3.zip`, compute its SHA256 hash in PowerShell and compare against Jenkins's `orderdesk-v3.sha256` artifact:
```powershell
Get-FileHash ./orderdesk-v3.zip -Algorithm SHA256
```
