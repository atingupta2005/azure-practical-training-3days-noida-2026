# Release Readiness (`M04`)

Your trainer supplies `orderdesk-v1.zip` and `orderdesk-v2.zip` (or you can build them locally using `day-01/modern-app/Build-Releases.ps1`) along with their SHA256 hashes. From `day-01/modern-app/`:

```powershell
Get-FileHash ./artifacts/orderdesk-v1.zip -Algorithm SHA256
Get-FileHash ./artifacts/orderdesk-v2.zip -Algorithm SHA256
```

Compare both hashes with the approved values before deploying.

For each modern release (`v1` → `v2` → `v1`), record `/health` and `/api/orders` (`101 Ready`, `102 Pending`). For IIS on `grp0X-iis`, verify both localhost and `Client Test VM (shared-probe)` responses show the expected release. Both applications must end Day 1 on **`v1`**.
