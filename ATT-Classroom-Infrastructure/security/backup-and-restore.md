# Backup and Restore Guide

---

## 1. Existing Automated & Baseline Backups on `shared-jenkins`

| Artifact | Location on VM | Schedule / Retention | Contents |
| --- | --- | --- | --- |
| **Pre-hardening Baseline Backup** | `/root/backups/baseline-20261220-090329/` | Static baseline (Batch 1) | Original UFW rules, Nginx configs, SSH config, `/etc/guacamole/user-mapping.xml`, Mattermost `config.json` |
| **Pre-HTTPS Backup** | `/root/backups/pre-https-*` | Static baseline (Batch 2) | Pre-TLS `/etc/nginx/sites-available/jenkins`, `/etc/nginx/nginx.conf`, Mattermost `config.json` |
| **Daily Automated Backup** | `/root/backups/daily/<YYYYMMDD-HHMMSS>/` | Daily at `20:30 UTC` via `/etc/cron.d/att-daily-backup` (7-day retention) | Full PostgreSQL `pg_dumpall`, `/etc/nginx`, `/etc/letsencrypt`, `/opt/mattermost/config`, `/etc/guacamole/user-mapping.xml` |
| **Initial Verified Daily Run** | `/root/backups/daily/20261220-091726/` | Completed & verified | Verified PostgreSQL dump + config tar archive |

---

## 2. Manual On-Demand Backup (Before Any Change)

Run as `root` on `shared-jenkins`:

```bash
/opt/att-ops/daily-backup.sh
```

To also back up Jenkins job definitions and configuration (`$JENKINS_HOME` excluding large workspaces/artifacts):

```bash
TS=$(date -u +%Y%m%d-%H%M%S)
tar -czf "/root/backups/jenkins-meta-${TS}.tar.gz" --exclude='workspace' --exclude='builds/*/archive' /var/lib/jenkins/*.xml /var/lib/jenkins/jobs/*/config.xml
```

---

## 3. Restore Procedures

### A. Restore Nginx or Mattermost Configuration
1. Copy the desired timestamped config back from `/root/backups/daily/<TS>/configs.tar.gz` or `/root/backups/baseline-20261220-090329/`.
2. Validate syntax: `nginx -t` (for Nginx) or `jq . /opt/mattermost/config/config.json` (for Mattermost).
3. Reload gracefully: `systemctl reload nginx` or `systemctl restart mattermost`.

### B. Restore PostgreSQL Databases (Mattermost / Guacamole / Apps)
1. Stop write-heavy services first: `systemctl stop mattermost`.
2. Verify target dump exists inside `/root/backups/daily/<TS>/all-databases.sql.gz`.
3. Restore: `zcat /root/backups/daily/<TS>/all-databases.sql.gz | sudo -u postgres psql`.
4. Start Mattermost: `systemctl start mattermost`.
5. Run `/opt/att-ops/health-check.sh` to verify HTTP/HTTPS endpoints and DB readiness.
