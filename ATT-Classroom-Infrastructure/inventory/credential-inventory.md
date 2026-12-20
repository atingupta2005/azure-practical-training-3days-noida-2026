# Credential Inventory (Sanitized — Zero Secret Values)

| Service | Account / Identifier | Credential Type | Secure Storage Location | Status | Rotation Recommendation |
|---|---|---|---|---|---|
| **Azure VM SSH** | `azureuser` | ED25519 SSH key + OS password | Trainer `~/.ssh/id_ed25519` + `/home/azureuser/.ssh/authorized_keys` | Available (key verified) | Keep key-based SSH; rotate/disable password auth only after confirming direct key access from trainer network |
| **Mattermost Admin** | `atingupta2005` | Password | `/root/mattermost-admin-credentials.txt` (`chmod 600`, `root:root`) | Available | Rotate after course if shared across trainers |
| **Mattermost Students** | `user01`–`user20` | Passwords (`20`) | `/root/mattermost-classroom-credentials.csv` (`chmod 600`, `root:root`) | Available | Single-cohort classroom passwords; retire/rotate after course |
| **PostgreSQL (`mattermost`)** | `mmuser` / `postgres` | DB Password / Local Peer | `/opt/mattermost/config/config.json` (`SqlSettings.DataSource`, `mattermost:mattermost`) | Active (loopback `scram-sha-256`) | Not required; bound to `127.0.0.1` only |
| **Jenkins Admin** | `trainer` | Password / API token | `_trainer-prep/jenkins-credentials-private.txt` (gitignored) & Jenkins `/var/lib/jenkins/users/` | Available | Rotate if cohort ends |
| **Apache Guacamole** | `trainer`, `user01`–`user20` + RDP `labadmin` | XML mapping (`85` RDP, `21` SSH) | `/etc/guacamole/user-mapping.xml` (`chmod 640`, `root:2001`) + `_trainer-prep/student-master-lab-sheet.csv` | Available | Migrate to PostgreSQL auth extension (`guacamole-auth-jdbc-postgresql`) in next maintenance window |
| **TLS Certificates** | `azurelinuxvm.centralindia.cloudapp.azure.com` | Let's Encrypt RSA/ECDSA keypair | `/etc/letsencrypt/live/azurelinuxvm.centralindia.cloudapp.azure.com/privkey.pem` (`root` only) | Valid until `2027-03-20` | Auto-renewed by `certbot.timer` |
