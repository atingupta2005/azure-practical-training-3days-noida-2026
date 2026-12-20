# Implementation Report

**Execution Date:** 2026-12-20  
**Approval Reference:** Explicit user approval of Phase 1 audit plan (`Batches 1–4`).

---

## 1. Summary of Changes Implemented

### Batch 1 — Backups, Access Hardening & Container Isolation
- Created full timestamped baseline backup at `/root/backups/baseline-20261220-090329` (UFW, Nginx, SSH, Guacamole `user-mapping.xml`, Mattermost `config.json`).
- Deployed workstation ED25519 SSH public key to `/home/azureuser/.ssh/authorized_keys` (`0600`).
- Restricted `/etc/guacamole/user-mapping.xml` to `root:2001` (`chmod 640`) and ran `guacamole` container on `127.0.0.1:8081` with `--group-add 2001`.
- Rebound `guacd` strictly to `172.17.0.1:4822` (`docker0`) instead of `0.0.0.0`.
- Enabled `ufw` allowing `22/tcp`, `80/tcp`, `443/tcp`, and `docker0 -> 172.17.0.1:4822` only.
- Removed overly broad Azure NSG rule `port-all` (`110`), leaving `allow-http-80`, `allow-https-443`, and `allow-ssh-trainer`.

### Batch 2 — Let's Encrypt HTTPS & Reverse-Proxy Compatibility
- Created pre-TLS backup at `/root/backups/pre-https-*`.
- Hardened `/etc/nginx/nginx.conf` to `ssl_protocols TLSv1.2 TLSv1.3;`.
- Installed `certbot` `2.9.0` + `python3-certbot-nginx` and obtained valid Let's Encrypt certificate for `azurelinuxvm.centralindia.cloudapp.azure.com`.
- Updated `/etc/nginx/sites-available/jenkins` with `listen 443 ssl http2;` virtual host preserving all three routes (`/`, `/guacamole/`, `/chat/`), WebSocket upgrades, `client_max_body_size 100M`, `Host $http_host`, `X-Forwarded-Proto $scheme`, and **zero HTTP-to-HTTPS redirect** so HTTP `:80` URLs keep working.
- Updated Mattermost `ServiceSettings.SiteURL` to `https://azurelinuxvm.centralindia.cloudapp.azure.com/chat` and `AllowCorsFrom` to allow both HTTP and HTTPS origins.
- Verified `certbot renew --dry-run` (`success`) and active `certbot.timer`.

### Batch 3 — Mattermost Classroom Readiness
- Added `atingupta2005` as member across all 5 core channels (`announcements`, `classroom-discussion`, `doubts-questions`, `learning-resources`, `polls`).
- Updated `#announcements` channel header with trainer-only usage guidance (documented unlicensed edition limit `licenses = 0`).
- Created 4 private team channels (`group-01`..`group-04`) assigning `user01`–`05`, `06`–`10`, `11`–`15`, `16`–`20` + `atingupta2005` (`6` members each).
- Verified messaging, file sharing, Matterpoll voting, and WebSockets, then deleted temporary test messages.

### Batch 4 — Swap, Daily Backup Cron & Health Check
- Provisioned `2 GiB` `/swapfile` (persisted in `/etc/fstab`).
- Installed `/opt/att-ops/daily-backup.sh` + `/etc/cron.d/att-daily-backup` (`20:30 UTC` daily, 7-day retention) and ran initial backup (`/root/backups/daily/20261220-091726/`).
- Installed read-only `/opt/att-ops/health-check.sh`.

### Batch 5 — Approved Post-Review Enhancements
- Backed up `/var/lib/jenkins/init.groovy.d/01-setup.groovy` and `JenkinsLocationConfiguration.xml` to `/root/backups/pre-jenkins-*/`, updated `<jenkinsUrl>` to `https://azurelinuxvm.centralindia.cloudapp.azure.com/`, restarted Jenkins, and confirmed persistence after startup (`JENKINS_READY=PASS HTTP_200`).
- Updated student-facing classroom links in `README.md`, `day-02/README.md`, `day-03/README.md`, `shared/lab-connections.md`, `shared/lab-matrix.md` (and trainer-only markdown/MCQ CSV) to the HTTPS FQDN while preserving HTTP `:80` compatibility notes.
- Added standalone [scripts/csv-to-matterpoll.py](../scripts/csv-to-matterpoll.py) (`--dry-run` default + `--execute` API posting into `#polls`) and verified API poll creation/cleanup (`MM_CSV_POLL_EXEC_AND_CLEANUP=PASS`).
- Confirmed via `POST /api/v4/schemes` that per-channel `#announcements` write restriction returns `HTTP 501` (`api.scheme.create_scheme.license.error`) on the unlicensed Mattermost edition; preserved channel header policy notice instead.

---

## 2. Preserved Services Unbroken

- Jenkins (`2.580.3`, `127.0.0.1:8080`, both jobs preserved)
- Guacamole & `guacd` (`127.0.0.1:8081`, Docker `29.1.3`)
- Mattermost (`12.2.1`, `127.0.0.1:8065`, team `ATT`, all 21 accounts, all 4 active plugins)
- PostgreSQL (`16.16`, `127.0.0.1:5432`)
- HTTP `:80` routes (`/`, `/guacamole/`, `/chat/`)
