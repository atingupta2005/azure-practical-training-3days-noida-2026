# Initial Baseline Audit Report Summary (Phase 1)

**Audit Date:** 2026-12-20 (pre-change read-only baseline)  
**Target Host:** `shared-jenkins` (`azurelinuxvm.centralindia.cloudapp.azure.com` / `20.219.142.167`, `shared-net-rg`)

> Detailed raw Phase 1 capture was saved in the session audit artifact prior to Batch 1–4 execution. This repository report records all confirmed baseline findings without secrets.

---

## 1. Host & OS Baseline Observed

- **OS & Kernel:** Ubuntu `24.04.5 LTS`, Linux kernel `7.0.0-1020-azure` (`x86_64`)
- **Azure VM Size:** `Standard_B4ls_v2` (`4 vCPU`, `7930 MiB` RAM)
- **Root Disk:** `29 GiB` (`37%` used initially before swap creation)
- **Swap:** None (`0 B`) at initial audit **(resolved in Batch 4 with 2 GiB `/swapfile`)**

---

## 2. Initial Network & Security Findings

| Finding | Initial State | Classification | Resolution Action |
| --- | --- | --- | --- |
| Azure NSG `port-all` (`110`) allowed `*` -> `*` | Publicly exposed wide-open rule | **FAIL (Fixed)** | Deleted NSG rule `port-all`; kept explicit rules `80`, `443`, `22` (trainer IP) |
| UFW host firewall inactive | Disabled | **WARNING (Fixed)** | Enabled UFW allowing `22`, `80`, `443`, and `docker0 -> 172.17.0.1:4822` |
| `guacd` TCP `4822` bound `0.0.0.0` | Exposed on VM | **WARNING (Fixed)** | Rebound `guacd` strictly to `172.17.0.1:4822` (`docker0`) |
| `/etc/guacamole/user-mapping.xml` readable by local users | `0644` permissions | **FAIL (Fixed)** | Restricted to `root:2001` (`chmod 640`), passed container read test + blocked `user01` |
| No HTTPS (`:443`) configured | HTTP `:80` only | **WARNING (Fixed)** | Issued Let's Encrypt TLS cert & added `:443` Nginx listeners alongside `:80` |
| Root `/swapfile` missing | No swap safety net | **WARNING (Fixed)** | Added `2 GiB` `/swapfile` (`fstab` persisted) |

---

## 3. Initial Services Preserved Verified

- **Jenkins `2.580.3`** (`systemd`, `127.0.0.1:8080`, `orderdesk-qa-demo` & `orderdesk-qa-pipeline`) — **PASS**
- **Mattermost `12.2.1`** (`systemd`, `127.0.0.1:8065`, team `ATT`, `user01`–`user20`, `atingupta2005`, 5 core channels, `matterpoll` `1.10.0`) — **PASS** (`licenses = 0` documented)
- **Guacamole + `guacd`** (Docker `29.1.3`, `127.0.0.1:8081`) — **PASS**
- **PostgreSQL `16.16`** (`systemd`, `127.0.0.1:5432`) — **PASS**
