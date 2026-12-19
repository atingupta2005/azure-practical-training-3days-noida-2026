# Advanced on request — trainer controlled
Distribute only after core work. Use saved outputs or an approved disposable environment; no changes to other learners' resources.

## M02: wrong source CIDR (paper exercise)
Given probe 10.20.1.4, target 10.20.2.4, a deny rule with source 10.20.3.0/24 and destination target port 80, predict why the deny does not match. Answer: probe is outside source prefix. Read actual rules with `az network nsg rule list -g $RG --nsg-name $Nsg -o table`. Do not apply the hypothetical rule.

## M03: distinguish three failures
A: token issued for ARM, not Storage. B: correct audience but no Blob Data Reader. C: correct identity and role, storage firewall denies access. Ask learner to identify the first diagnostic for each. Trainer answer: audience, scoped role, network policy respectively. Do not expose tokens or broaden permissions.

## M04: reject a false-positive release
On the retained V1, run `./scripts/Test-OrderDeskRelease.ps1 -AppUrl $AppUrl -ExpectedRelease v2` from Day 1 folder. Expected failure even when HTTP 200. Then run with v1 and expect PASS. No application change or cleanup required.

## M02 (Bonus): Network Watcher Next Hop
In **Azure Portal → Network Watcher → Next hop**:
1. Select your group's resource group (`$RG`), VM (`$TargetVM`), and NIC (`grp01-iisVMNic`).
2. Enter **Source IP:** `10.40.11.4` and **Destination IP:** `10.40.2.4` (Client Test VM).
3. Click **Next hop** — expected result: `VirtualNetwork` (proving `shared-vnet` routes directly between subnets with no custom UDR).
