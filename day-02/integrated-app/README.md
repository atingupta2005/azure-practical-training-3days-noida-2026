# Integrated OrderDesk App (V3)

.NET 10 Web API integrated with Azure Blob Storage, Azure SQL, and Key Vault (`M05`–`M08`).

| File | Purpose |
|---|---|
| `OrderDesk.csproj` | .NET 10 project file and Azure SDK dependencies |
| `Program.cs` | Minimal API endpoints (`/health`, `/api/orders`, `/api/document`, `/api/config`) |
| `Build.ps1` | Builds and packages `orderdesk-v3.zip` locally |
| `release.txt` | Release version marker (`v3`) |
