# Modern OrderDesk API (Day 1)

.NET 10 Web API used in Module 4 (`M04`) for App Service deployments (`v1` and `v2`).

| File | Purpose |
|---|---|
| `OrderDesk.csproj` | .NET 10 Web API project file |
| `Program.cs` | Minimal API serving `/health`, `/api/orders`, and `/` |
| `release.txt` | Release version marker (`v1` / `v2`) |
| `Build-Releases.ps1` | Builds `orderdesk-v1.zip` and `orderdesk-v2.zip` locally using `.NET 10` SDK |

To run locally for quick testing:
```powershell
dotnet run
```
Then open `http://localhost:5000/health` and `http://localhost:5000/api/orders`.
