# Release readiness (M04)

Trainer supplies both ZIP files in `modern-app/artifacts/` and their SHA256 hashes through the approved classroom channel. From the Day 1 directory:

```powershell
Get-FileHash ./modern-app/artifacts/orderdesk-v1.zip -Algorithm SHA256
Get-FileHash ./modern-app/artifacts/orderdesk-v2.zip -Algorithm SHA256
```
Compare both hashes with the trainer values. Missing files or a mismatch: stop, request a replacement. This is part of the existing deployment preparation, not an additional lab. ZIPs are not bundled in this draft because the .NET build has not run.

For each modern release: record health, version and orders 101/102 with statuses Ready/Pending. For IIS: check local and probe responses contain the exact expected version. The final state must be V1 for both applications.
