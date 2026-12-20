# Performance Assessment

**Target VM:** `shared-jenkins` (`Standard_B4ls_v2`, `4 vCPU`, `7930 MiB` RAM, `29 GiB` OS disk + `2 GiB` swap)  
**Target Workload:** 20 simultaneous classroom participants using Mattermost Chat, Apache Guacamole terminal sessions, Jenkins UI/builds, and local PostgreSQL `16.16`.

---

## 1. Observed Baseline Resource Utilization (Batch 4)

| Metric | Observed Value | Assessment |
| --- | --- | --- |
| **Memory Available** | `6326 MiB` available out of `7930 MiB` total | **PASS** — Healthy headroom (~80% free idle) |
| **Swap Configured** | `2 GiB` `/swapfile` (`0 MiB` used at idle) | **PASS** — Prevents OOM kill during burst Maven/dotnet/Jenkins builds |
| **Root Disk Usage** | `45%` used on `/` (`29 GiB` total) | **WARNING** — Monitor daily backups and Docker/Jenkins workspace growth across 3 days |
| **Nginx Upload Limit** | `client_max_body_size 100M;` | **PASS** — Supports large course slide decks and attachments in Mattermost |

---

## 2. Concurrency Capacity Evaluation (20 Participants)

1. **Mattermost (`12.2.1` + WebSockets):** Light memory footprint (~200–400 MiB) handles 20 concurrent HTTP/WebSocket clients easily.
2. **Apache Guacamole + `guacd` (20 terminal sessions):** Lightweight SSH/terminal streams consume modest CPU/RAM compared to full graphical RDP sessions; keeping dedicated heavy Windows RDP workloads off `shared-jenkins` (on Azure Bastion `user01-vm`–`user20-vm`) prevents CPU/memory contention.
3. **Jenkins Builds (`M08`):** Running builds sequentially per group (`4` groups rather than 20 uncoordinated simultaneous `dotnet publish` jobs) avoids CPU saturation and disk exhaustion on the `29 GiB` root volume.

---

## 3. Recommendations Without Resizing VM

- **Do NOT resize VM automatically** (4 vCPU / ~8 GiB RAM + 2 GiB swap is adequate for coordinated 4-group classroom usage).
- Run `/opt/att-ops/health-check.sh` morning, noon, and evening across Days 1–3 to watch `/` disk utilization stay below `80%`.
- Maintain 7-day automatic pruning in `/opt/att-ops/daily-backup.sh` so PostgreSQL dumps never fill the OS disk.
