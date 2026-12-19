# Day 1 quick reference
- **Browser login:** Always sign in to [Azure Portal](https://portal.azure.com) in a **new Incognito / InPrivate window** (`Ctrl+Shift+N`) with your `userXX@attt21.onmicrosoft.com` account.
- `az account show` — confirm active CLI subscription; `Get-AzContext` confirms separate PowerShell context.
- `az group show -n $RG` — inspect assigned group.
- `az network nsg rule list -g $RG --nsg-name $Nsg -o table` — inspect rules and priorities.
- `Resolve-DnsName` checks name resolution; `Test-NetConnection -Port 80` checks TCP; `Invoke-WebRequest` checks HTTP.
- `az vm identity show` — identity metadata, not proof of authorized storage access.
- `az webapp deploy --type zip` — publish prepared artifact; check version and business endpoint.
- IIS physicalPath selects release folder. Restore known-good folder after failure.
- Stop on unexpected errors; never paste secrets or tokens into screenshots.
