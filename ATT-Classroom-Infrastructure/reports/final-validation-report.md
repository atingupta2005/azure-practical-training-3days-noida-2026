# Final Validation Report & Multi-Pass Review (Phases 9 & 11)

**Verification Date:** 2026-12-20 (`09:21 UTC`)  
**Host:** `shared-jenkins` (`azurelinuxvm.centralindia.cloudapp.azure.com` / `20.219.142.167`, `shared-net-rg`)

---

## 1. Phase 9 Live Verification Matrix

| Area | Check Executed | Result | Observed Evidence |
| --- | --- | --- | --- |
| **Systemd Units** | `nginx`, `jenkins`, `mattermost`, `postgresql`, `docker`, `ssh`, `certbot.timer` | **PASS** | All 6 services `active`; `certbot.timer` `active (waiting)` |
| **Docker Containers** | `guacamole`, `guacd` | **PASS** | Both `running`; `guacd` bound strictly to `172.17.0.1:4822` (`docker0`) |
| **PostgreSQL** | `pg_isready -h 127.0.0.1 -p 5432` | **PASS** | `127.0.0.1:5432 - accepting connections` |
| **HTTP Routes Preserved (`:80`)** | `/`, `/guacamole/`, `/chat/` | **PASS** | External `curl.exe`: `/` -> `403` (Jenkins login guard), `/guacamole/` -> `200`, `/chat/` -> `200`; zero HTTP->HTTPS forced redirect |
| **HTTPS Routes Added (`:443`)** | `/`, `/guacamole/`, `/chat/` | **PASS** | External `curl.exe`: `/` -> `403`, `/guacamole/` -> `200`, `/chat/` -> `200` |
| **TLS Certificate & Renewal** | Python `ssl` handshake + `certbot renew --dry-run` | **PASS** | `CN=azurelinuxvm.centralindia.cloudapp.azure.com`, `Issuer=Let's Encrypt YE2`, `TLSv1.3`, valid until `Mar 20 08:14:02 2027 GMT`; `dry-run` succeeded |
| **Authenticated Jenkins** | HTTP & HTTPS API login (`test_jenkins_guac_auth.py`) + `<jenkinsUrl>` config | **PASS** | `JENKINS_HTTP=PASS HTTP_200`, `JENKINS_HTTPS=PASS HTTP_200` (`jobs=['orderdesk-qa-demo', 'orderdesk-qa-pipeline']`); `01-setup.groovy` & `JenkinsLocationConfiguration.xml` persisted at `https://azurelinuxvm.centralindia.cloudapp.azure.com/` |
| **Authenticated Guacamole** | HTTP & HTTPS login for trainer & `user01` | **PASS** | `GUAC_HTTP_TRAINER=PASS`, `GUAC_HTTP_USER01=PASS`, `GUAC_HTTPS_TRAINER=PASS`, `GUAC_HTTPS_USER01=PASS` |
| **WebSockets (`HTTP` & `HTTPS`)** | `WS` Upgrade handshake on `/chat/api/v4/websocket` & `/guacamole/websocket-tunnel` | **PASS** | `WS_MM_HTTP=101`, `WS_MM_HTTPS=101`, `WS_GUAC_HTTPS=101` |
| **Mattermost Logins & Channels** | Admin (`atingupta2005`) + Participant (`user01` HTTP/HTTPS) + 5 core channels + `group-01`–`group-04` | **PASS** | `MM_ADMIN_LOGIN_HTTPS=PASS`, `MM_USER01_LOGIN_HTTP=PASS`, `MM_USER01_LOGIN_HTTPS=PASS`; core channels = `21` members each, private group channels = `6` members each |
| **Mattermost Messaging & Files** | `doubts-questions` post, DM `user01->user02`, Group DM, PDF upload + `user01` download | **PASS** | `MM_USER01_CHANNEL_POST=PASS`, `MM_USER01_DM_TO_USER02=PASS`, `MM_GROUP_MESSAGE=PASS`, `MM_FILE_UPLOAD_AND_USER01_DOWNLOAD=PASS` |
| **Matterpoll (`1.10.0`) & CSV Importer** | `/poll` creation, `user01` interactive vote, and `scripts/csv-to-matterpoll.py` | **PASS** | `MM_MATTERPOLL_CREATE=PASS`, `MM_MATTERPOLL_ACTION_VOTE=HTTP_200 HAS_TOTAL_VOTES=True`, `MM_CSV_POLL_EXEC_AND_CLEANUP=PASS` |
| **Announcements Moderation** | `user01` post test + `POST /api/v4/schemes` (`scope: channel`) | **BLOCKED (License)** / **WARNING** | `MM_ANNOUNCEMENTS_USER01_POST=ALLOWED_UNLICENSED_EDITION`; `POST /schemes` returned `HTTP 501` (`api.scheme.create_scheme.license.error`); channel header policy applied without breaking other channels |
| **Direct HTTPS by Bare IP (`https://20.219.142.167/`)** | Hostname certificate validation on raw IPv4 | **WARNING** | Let's Encrypt cert covers DNS FQDN `azurelinuxvm.centralindia.cloudapp.azure.com` only; direct IP triggers hostname mismatch (documented in `participant-guide.md`) |
| **Direct SSH Port `22` From Local PC** | TCP `22` outbound from local workstation | **BLOCKED** | Local workstation outbound `22` hung/timed out; all VM administration verified cleanly over Azure `RunCommand` HTTPS `443` |
| **Resource Headroom & Backup** | Swap, disk, memory, daily cron backup | **PASS / WARNING** | `mem_avail_mb=6326`, `swap_used_mb=0`, `/root/backups/daily/20261220-091726` verified; `disk_root=45%` (`WARNING` to monitor during builds) |

---

## 2. Phase 11 — Five-Pass Independent Review

### Pass 1 — Functional Review
- **Finding:** All classroom applications (Jenkins `2.580.3`, Guacamole + `guacd`, Mattermost `12.2.1` + `matterpoll` `1.10.0`, PostgreSQL `16.16`) respond properly on both `:80` and `:443`, with verified authenticated sessions, WebSocket upgrades (`101`), file transfers, and poll voting.
- **Severity:** Info (`PASS`)
- **Evidence:** `task-3545`, `task-3509`, `test_jenkins_guac_auth.py`, `curl.exe` outputs (`2026-12-20`).
- **Action / Limitation:** Temporary test posts and polls were cleaned up immediately after verification; Mattermost `#polls`, `classroom-discussion`, and `group-01`–`group-04` retain clean starting state.

### Pass 2 — Security Review
- **Finding:** Azure NSG `port-all` (`110`) removed; UFW enabled allowing only `22`, `80`, `443`, and `docker0 -> 4822`; backend ports (`5432`, `8080`, `8065`, `8081`, `4822`, `8443`) remain private; `/etc/guacamole/user-mapping.xml` hardened to `root:2001` (`0640`); zero secrets in `ATT-Classroom-Infrastructure/`.
- **Severity:** Medium resolved (`PASS` / `WARNING`)
- **Evidence:** `ufw status numbered`, `ls -ld /etc/guacamole/user-mapping.xml` (`-rw-r----- 1 root 2001`), Python TLS check (`TLSv1.3`), secret scan (`0` hits).
- **Remaining Limitations:** SSH password login was preserved so trainer workflows are not locked out if outbound TCP `22` is restricted or key auth is skipped; `user01`–`user20` on Mattermost remain standard non-admin accounts.

### Pass 3 — Compatibility Review
- **Finding:** Adding HTTPS (`:443`) did **not** disturb HTTP `:80` URLs, Jenkins API, Guacamole logins, Mattermost logins/CORS, or WebSocket upgrades (`101`) over either protocol. `<jenkinsUrl>` in both `/var/lib/jenkins/init.groovy.d/01-setup.groovy` and `JenkinsLocationConfiguration.xml` was updated to `https://azurelinuxvm.centralindia.cloudapp.azure.com/` and verified post-restart.
- **Severity:** Info (`PASS`)
- **Evidence:** All 6 HTTP & HTTPS external `curl.exe` checks, dual-origin HTTP & HTTPS logins for `user01` & trainer, `WS_MM_HTTP=101`, `WS_MM_HTTPS=101`, `WS_GUAC_HTTPS=101`, `task-3664` (`JENKINS_READY=PASS HTTP_200`).
- **Remaining Limitations:** None for reverse-proxy/TLS compatibility.

### Pass 4 — Classroom Usability Review
- **Finding:** All 20 participant accounts (`user01`–`user20`) exist in team `ATT`, all 5 core channels contain 21 members (`user01`–`user20` + `atingupta2005`), private group coordination channels (`group-01`–`group-04`) match the 4 course teams, and `participant-guide.md` + draft welcome/poll/troubleshooting content (`course-material/proposed-content.md`) are prepared.
- **Severity:** Minor (`WARNING` for unlicensed Mattermost edition)
- **Evidence:** `task-3509` channel counts (`members=21` core, `members=6` per `group-0X`), `MM_ANNOUNCEMENTS_USER01_POST=ALLOWED_UNLICENSED_EDITION`.
- **Remaining Limitations:** Programmatic read-only lock on `#announcements` requires a paid Mattermost license (`licenses = 0`); mitigated via `#announcements` header guidance.

### Pass 5 — Operational Review
- **Finding:** VM has timestamped pre-hardening & pre-TLS backups, automated daily `pg_dumpall` + config backups (`20:30 UTC` via cron, 7-day retention), `2 GiB` swap configured, `certbot.timer` active for TLS renewal, and read-only health/service/TLS scripts documented under `ATT-Classroom-Infrastructure/scripts/`.
- **Severity:** Low (`PASS` / `WARNING`)
- **Evidence:** `/root/backups/daily/20261220-091726` exists (`drwxr-xr-x` / `drwx------`), `certbot.timer active (waiting)`, `disk_root=45%`, `mem_avail_mb=6326`, `swap_used_mb=0`.
- **Remaining Limitations:** `/` disk (`29 GiB` total) sits at `45%`; periodic monitoring during `M08` Jenkins builds is advised.
