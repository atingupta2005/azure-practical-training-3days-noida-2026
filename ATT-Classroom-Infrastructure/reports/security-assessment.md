# Security Assessment

**Assessment Date:** 2026-12-20  
**Scope:** Azure NSG, UFW host firewall, TLS configuration, Guacamole/PostgreSQL/Jenkins/Mattermost isolation, and secret hygiene.

---

## 1. Network Exposure & Firewall Posture

| Layer / Port | Target | Status After Hardening | Verification |
| --- | --- | --- | --- |
| Azure NSG `shared-jenkins-nsg` | `* -> 80`, `* -> 443`, `<trainer-cidr> -> 22` | **PASS** | `port-all` rule (`110`) removed; backend ports `8080`, `8081`, `8065`, `5432`, `4822`, `8443` never exposed externally |
| Ubuntu `ufw` firewall | Incoming `22/tcp`, `80/tcp`, `443/tcp`, `docker0` -> `4822/tcp` | **PASS** | Active and persistent across reboots |
| `guacd` container port | `172.17.0.1:4822` (`docker0` bridge only) | **PASS** | Verified zero `0.0.0.0:4822` binding |
| `postgres`, `jenkins`, `mattermost`, `guacamole` | Loopback `127.0.0.1` (`5432`, `8080`, `8065`, `8081`) | **PASS** | Accessible publicly only through Nginx reverse proxy (`:80` / `:443`) |

---

## 2. TLS & Cryptographic Posture

- **Public Certificate:** Let's Encrypt certificate for `azurelinuxvm.centralindia.cloudapp.azure.com` (`Issuer: Let's Encrypt YE2`, expires `2027-03-20 08:14:02 GMT`).
- **Protocols Enforced:** `TLSv1.2 TLSv1.3` configured in `/etc/nginx/nginx.conf`.
- **Automatic Renewal:** `certbot.timer` (`systemd`) active; `certbot renew --dry-run` passed.
- **Direct Public IP (`https://20.219.142.167/`) Caveat:** Let's Encrypt standard certificates validate the DNS hostname, not the bare IPv4 address. Direct HTTPS by IP presents a hostname mismatch warning; participants should connect to `https://azurelinuxvm.centralindia.cloudapp.azure.com/...` (or use preserved HTTP URLs if needed).

---

## 3. Secrets & Local File Privilege Isolation

- **Guacamole Mapping File (`/etc/guacamole/user-mapping.xml`):** Hardened from world-readable to `root:2001` (`chmod 640`), with `guacamole` container granted supplementary group `2001`. Verified `user01` (`uid=1001`–class shell user) cannot read credentials (`USER01_BLOCKED_OK`) while Guacamole reads cleanly (`GUAC_CONTAINER_READ_OK`).
- **SSH Authentication:** ED25519 key deployed for `azureuser`; SSH password auth was not disabled blindly without breaking trainer workflows (no key-only lockout introduced).
- **Mattermost Roles & Announcements:** All `user01`–`user20` accounts verified non-admin (`system_user`). Unlicensed Mattermost edition (`licenses = 0`) permits participant API posts in `#announcements`; mitigated via channel header guidance (`WARNING`).
- **Repository Secret Hygiene:** Zero plaintext passwords, tokens, DB credentials, SSH private keys, or trainer IPs committed inside `ATT-Classroom-Infrastructure/`.
