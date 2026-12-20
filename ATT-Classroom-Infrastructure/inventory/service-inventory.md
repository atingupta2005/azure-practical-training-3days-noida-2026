# Service Inventory

| Service | Runtime / Version | Bind / Port | State | Notes |
|---|---|---|---|---|
| **Nginx** | `nginx/1.24.0` (`systemd`) | `0.0.0.0:80`, `0.0.0.0:443` | `active` | Reverse proxy for `/`, `/guacamole/`, `/chat/`; HTTP `:80` preserved without forced HTTPS redirect |
| **Jenkins** | `2.580.3` / OpenJDK `21.0.13.1` (`systemd`) | `127.0.0.1:8080` | `active` | `73` plugins, `useSecurity=true`, jobs: `orderdesk-qa-pipeline`, `orderdesk-qa-demo` |
| **Guacamole** | `guacamole/guacamole:latest` (Docker) | `127.0.0.1:8081` | `running` | Bridge container, `--group-add 2001`, connects to `guacd` via `172.17.0.1:4822`; `85` RDP + `21` SSH defs |
| **Guacd** | `guacamole/guacd:latest` (Docker) | `172.17.0.1:4822` | `running` | Bound strictly to internal `docker0` interface (`-b 172.17.0.1`); preserves `127.0.0.1:22` SSH |
| **Mattermost** | `12.2.1` Enterprise-Ready binary (unlicensed) | `127.0.0.1:8065` | `active` | Team `ATT`, PostgreSQL backend, `/chat/` subpath; plugins: Matterpoll `1.10.0`, Calls, Playbooks, Agents, NPS |
| **PostgreSQL** | `16.16` (`16/main`, `systemd`) | `127.0.0.1:5432` | `active` | `scram-sha-256` local auth, `max_connections=100`, `mattermost` DB (`17 MB`) |
| **Certbot** | `2.9.0` (`certbot.timer`) | HTTP-01 webroot `/var/www/html` | `active` | Auto-renewing Let's Encrypt cert for `azurelinuxvm.centralindia.cloudapp.azure.com` |
