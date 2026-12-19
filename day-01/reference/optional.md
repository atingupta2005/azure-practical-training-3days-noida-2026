# Optional reinforcement — no scheduled time
Only after mandatory completion; use assigned resources and existing sessions. No new resource creation.

## M01: compare resource IDs
```powershell
az network nsg show -g $RG -n $Nsg --query id -o tsv
(Get-AzResource -ResourceGroupName $RG -Name $Nsg -ResourceType Microsoft.Network/networkSecurityGroups).ResourceId
```
Both IDs should refer to the same NSG (case differences are immaterial). Explain why two logins do not imply two resources.

## M02: inspect existing rules
```powershell
az network nsg rule list -g $RG --nsg-name $Nsg --query '[].{name:name,priority:priority,access:access}' -o table
```
Predict the winning rule for the lab's source and destination. No changes. Expected: injected deny absent after recovery.

## M03: compare RBAC scopes
Portal → assigned RG → Access control (IAM) → View my access. Identify inherited and direct roles if available. Do not modify assignments. Explain why a role at subscription scope can affect an RG.

## M04: validate retained release
From the Day 1 folder run `./scripts/Test-OrderDeskRelease.ps1 -AppUrl $AppUrl -ExpectedRelease v1`. Expected PASS. Explain why the order check matters in addition to health. No redeployment required.

## M04 (Bonus): Inspect App Service Deployment Logs & IIS Site State
- **App Service (Portal):** Open `$App` → **Deployment → Deployment Center → Logs** to see Kudu Zip Push Deploy timestamps and commit status.
- **IIS Target VM (Bastion PowerShell):** Run `& "$env:windir\system32\inetsrv\appcmd.exe" list site OrderDeskLab /config` to inspect the live `physicalPath` and bindings without changing anything.
