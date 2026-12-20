# Day 1 quick reference

## Login & Group Values
- **Browser login:** Open [Azure Portal](https://portal.azure.com) in a **new Incognito / InPrivate window** (`Ctrl+Shift+N`) using `userXX@attt21.onmicrosoft.com`.
- **Cloud Shell:** Click **`>_`** in the top bar → **Switch to PowerShell**.

| Group | Resource Group | IIS Target VM (`10.40.1X.4`) | App Service | Storage Account |
|---|---|---|---|---|
| **Group 1** (`user01`–`05`) | `grp01-rg` | `grp01-iis` (`10.40.11.4`) | `https://grp01-nd26-app.azurewebsites.net` | `grp01nd26st` |
| **Group 2** (`user06`–`10`) | `grp02-rg` | `grp02-iis` (`10.40.12.4`) | `https://grp02-nd26-app.azurewebsites.net` | `grp02nd26st` |
| **Group 3** (`user11`–`15`) | `grp03-rg` | `grp03-iis` (`10.40.13.4`) | `https://grp03-nd26-app.azurewebsites.net` | `grp03nd26st` |
| **Group 4** (`user16`–`20`) | `grp04-rg` | `grp04-iis` (`10.40.14.4`) | `https://grp04-nd26-app.azurewebsites.net` | `grp04nd26st` |

## Key Commands & Checks
- `az account show` / `Get-AzContext` — confirm active CLI and PowerShell subscription + tenant.
- `az group show -n $RG` — inspect your group's resource group.
- `az network nsg rule list -g $RG --nsg-name $Nsg -o table` — verify `deny-probe-http` (`100`) vs `allow-probe-http` (`200`).
- `Resolve-DnsName $TargetDNS` → `Test-NetConnection $TargetIP -Port 80` → `Invoke-WebRequest "http://$TargetDNS/" -UseBasicParsing` — verify DNS, TCP 80, and HTTP separately from `shared-probe`.
- **Network Watcher → IP flow verify** — test Inbound TCP port `80` from `10.40.2.4` to `$TargetIP` (`Allowed` vs `Denied`).
- `az vm identity show -g $RG -n $TargetVM` — confirm System-Assigned Identity (`PrincipalId`), then verify `proof.txt` read via IMDS (`169.254.169.254`) from `grp0X-iis`.
- `az webapp deploy -g $RG -n $App --src-path ./orderdesk-v1.zip --type zip` (or Kudu **Zip Push Deploy**) — deploy `v1` → `v2` → rollback `v1`.
- `Set-ItemProperty 'IIS:\Sites\OrderDeskLab' -Name physicalPath -Value 'C:\OrderDeskLab\v1'` — switch IIS release folder on `grp0X-iis`.
- Never print or commit IMDS tokens, secrets, or personal credentials.
