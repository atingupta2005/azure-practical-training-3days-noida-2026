# Credential Storage Guide

---

## 1. Core Security Rules

1. **Zero secrets in Git or documentation:** This repository must never contain plaintext passwords, API tokens, SAS keys, connection strings with credentials, SSH private keys, TLS private keys, or session cookies.
2. **Pre-commit & Post-write verification:** `.gitignore` inside `ATT-Classroom-Infrastructure/` explicitly excludes `*.pem`, `*.key`, `*.pfx`, `*.env`, `*credentials*`, `*password*`, `*secret*`, and `.ssh/`.
3. **Trainer Distribution:** Participant passwords and trainer service credentials are shared privately in person or via encrypted trainer-only files outside version control.

---

## 2. Secure Storage Locations

| Environment | Storage Mechanism | Access Policy |
| --- | --- | --- |
| **Shared Classroom VM** | `/root/mattermost-admin-credentials.txt`, `/root/mattermost-classroom-credentials.csv` | `root`-only permissions (`0600`) |
| **Let's Encrypt TLS Keys** | `/etc/letsencrypt/live/azurelinuxvm.centralindia.cloudapp.azure.com/privkey.pem` | `root`-only inside `/etc/letsencrypt/archive/` |
| **Guacamole User Mapping** | `/etc/guacamole/user-mapping.xml` | Owned by `root:guac-config` (GID `2001`), mode `0640`; unreadable by normal Linux accounts (`user01`–`user20`) |
| **PostgreSQL & App Secrets** | Service-specific root/service-owned configs (`/opt/mattermost/config/config.json`, Jenkins `$JENKINS_HOME`) | Readable only by root and dedicated service users (`mattermost`, `jenkins`, `postgres`) |
| **Workstation SSH Keys** | User profile `~/.ssh/id_ed25519` (private) / `~/.ssh/authorized_keys` (public on VM) | User-only permissions (`0600` on private key) |

---

## 3. Incident Response (If a Secret Is Ever Exposed)

1. Immediately rotate the exposed credential on `shared-jenkins` (or Azure Entra ID / Key Vault).
2. Remove the secret file or rewrite Git history if it was ever staged or committed (`git filter-repo` before force-pushing).
3. Record the rotation date in an out-of-band trainer log (not in plaintext Git notes).
