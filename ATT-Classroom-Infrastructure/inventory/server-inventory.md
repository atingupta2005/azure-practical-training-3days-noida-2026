# Server Inventory

| Field | Observed Value |
|---|---|
| **Hostname** | `shared-jenkins` |
| **Public FQDN** | `azurelinuxvm.centralindia.cloudapp.azure.com` |
| **Public IP** | `20.219.142.167` |
| **Cloud / Region / RG** | Microsoft Azure / `Central India` / `shared-net-rg` |
| **VM Size** | `Standard_B4ls_v2` (`4 vCPU`, `7930 MiB` RAM) |
| **OS & Kernel** | `Ubuntu 24.04.5 LTS` (`7.0.0-1020-azure`, `x86_64`) |
| **Swap** | `2 GiB` `/swapfile` (added in Batch 4; baseline was `0`) |
| **OS Disk** | `29 GiB` `Premium_LRS` (`45%` used after swapfile + Certbot packages; inodes `5%` used) |
| **Time Sync** | `systemd-timesyncd` / NTP `active`, clock synchronized (`UTC`) |
| **SSH Admin User** | `azureuser` (`~/.ssh/authorized_keys` ED25519 key configured) |
