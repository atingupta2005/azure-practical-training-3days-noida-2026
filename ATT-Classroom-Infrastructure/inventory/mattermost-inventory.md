# Mattermost Inventory

**Last verified:** 2026-12-20  
**Host:** `shared-jenkins` (`azurelinuxvm.centralindia.cloudapp.azure.com`)

---

## 1. Installation Summary

| Field | Observed Value |
| --- | --- |
| Product & Version | Mattermost `12.2.1` (native Ubuntu package `mattermost`) |
| Edition / License | Unlicensed (`SELECT count(*) FROM licenses;` = `0`) |
| Bind Address & Port | `127.0.0.1:8065` (`systemd` service `mattermost.service`, enabled) |
| Base Subpath | `/chat/` (`ServiceSettings.SiteURL = https://azurelinuxvm.centralindia.cloudapp.azure.com/chat`) |
| HTTP Compatibility | Preserved via Nginx `:80` proxy (`AllowCorsFrom` covers both `http://` and `https://`) |
| Database Backend | Local PostgreSQL `16.16` on `127.0.0.1:5432` |
| WebSocket Endpoint | `ws(s)://azurelinuxvm.centralindia.cloudapp.azure.com/chat/api/v4/websocket` |
| Max Upload Limit (Nginx) | `100M` (`client_max_body_size 100M;`) |

---

## 2. Team & Users

| Category | Account(s) | Role / Status |
| --- | --- | --- |
| Team / Workspace | `ATT` | Active workspace |
| Administrator | `atingupta2005` (`atingupta2005@gmail.com`) | System Administrator (`system_admin`) |
| Participants (20) | `user01` through `user20` | Standard participant accounts (non-admin) |

---

## 3. Active Plugins

| Plugin ID | Version / Purpose | Status |
| --- | --- | --- |
| `com.github.matterpoll.matterpoll` | `1.10.0` — Slash-command polling (`/poll`) | Active & enabled |
| `com.mattermost.calls` | Voice/calls plugin (TCP/UDP `8443` remains closed externally) | Active (preserved) |
| `mattermost-ai` | Agents plugin | Active (preserved) |
| `playbooks` | Playbooks plugin | Active (preserved) |

---

## 4. Channels & Access Summary

| Channel Name | Type | Purpose |
| --- | --- | --- |
| `announcements` | Public | Trainer announcements, daily schedule, and important updates (policy-enforced; see limitations below) |
| `classroom-discussion` | Public | General class discussion and peer collaboration |
| `doubts-questions` | Public | Technical doubts, Q&A, and lab troubleshooting |
| `learning-resources` | Public | Slides, links, reference PDFs, and shared files |
| `polls` | Public | Classroom knowledge checks and Matterpoll polls |
| `group-01` | Private | Group 01 collaboration (`user01`–`user05` + trainer) |
| `group-02` | Private | Group 02 collaboration (`user06`–`user10` + trainer) |
| `group-03` | Private | Group 03 collaboration (`user11`–`user15` + trainer) |
| `group-04` | Private | Group 04 collaboration (`user16`–`user20` + trainer) |

**Edition Limitation (`announcements`):** Because `licenses` count is `0`, Mattermost Channel Moderation Schemes cannot restrict posting permissions programmatically via license features (`user01` test post succeeded over API, test post deleted). A channel header policy notice directs participants to read `announcements` and post questions in `doubts-questions`.
