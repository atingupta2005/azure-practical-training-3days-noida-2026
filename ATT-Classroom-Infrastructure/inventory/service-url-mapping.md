# Complete Service-to-URL Mapping & TLS Evaluation

**Host:** `shared-jenkins` (`azurelinuxvm.centralindia.cloudapp.azure.com` / `20.219.142.167`, `shared-net-rg`)  
**Discovery Basis:** Full `ss -tulnp`, `docker ps -a`, `systemctl list-units --state=running`, `/etc/nginx/sites-enabled/*`, `/etc/nginx/conf.d/*`, and process scan (`2026-12-20`).

---

## 1. Discovered Web-Accessible Services (Nginx HTTP `:80` + HTTPS `:443`)

| Service | Current HTTP URL / Path | Backend Bind / Port | Implemented HTTPS URL | Functional Test Status & Evidence |
| --- | --- | --- | --- | --- |
| **Jenkins (`2.580.3`)** | `http://azurelinuxvm.centralindia.cloudapp.azure.com/` | `127.0.0.1:8080` (`java`) | `https://azurelinuxvm.centralindia.cloudapp.azure.com/` | **PASS** — Login, `/crumbIssuer/api/json`, `70/70` plugins, jobs (`orderdesk-qa-demo`, `orderdesk-qa-pipeline`), build console output (`HTTP_200`), `<jenkinsUrl>` persistent HTTPS URL, zero reverse-proxy warning (`/manage` `reverse_proxy_broken_warning=False`) |
| **Apache Guacamole** | `http://azurelinuxvm.centralindia.cloudapp.azure.com/guacamole/` | `127.0.0.1:8081` (`guacamole` container) | `https://azurelinuxvm.centralindia.cloudapp.azure.com/guacamole/` | **PASS** — Login (`trainer` + `user01`), connection tree (`26` trainer defs / `4` user01 defs across `rdp` & `ssh`), live `WSS` tunnel `HTTP/1.1 101` with rendered terminal frames via `guacd`, clipboard enabled by default (no `disable-copy`/`disable-paste` flags) |
| **Mattermost (`12.2.1`)** | `http://azurelinuxvm.centralindia.cloudapp.azure.com/chat/` | `127.0.0.1:8065` (`mattermost`) | `https://azurelinuxvm.centralindia.cloudapp.azure.com/chat/` | **PASS / WARNING** — Login (`atingupta2005`, `user01`), session persistence (`active_sessions=6`), `5` core channels + `group-01`–`group-04`, DMs, Group DMs, Matterpoll `/poll` + interactive vote (`HTTP_200`), PDF upload/download, `WS`/`WSS` `101`; `#announcements` hard write-lock **BLOCKED (License)** (`HTTP 501`) |
| **Let's Encrypt ACME Challenge** | `http://azurelinuxvm.centralindia.cloudapp.azure.com/.well-known/acme-challenge/` | `/var/www/html` (`certbot` webroot) | `N/A` *(HTTP-01 stays `:80` per ACME standard)* | **PASS** — Certbot `2.9.0` renewal dry-run succeeded; `certbot.timer` active |

---

## 2. Non-Web, Internal & CLI Services (TLS Not Exposed via Nginx)

| Service / Component | Interface / Bind | Current URL/Path | Requires Nginx HTTPS? | How Secure Communication & Isolation Are Achieved |
| --- | --- | --- | --- | --- |
| **`guacd` (Guacamole Daemon)** | `172.17.0.1:4822` (`docker0` bridge) | None (internal binary Guacamole protocol) | **No** *(Non-HTTP proxy daemon)* | Rebound from `0.0.0.0` to `172.17.0.1:4822`; UFW permits only `docker0 -> 172.17.0.1:4822`; external browsers connect over HTTPS/WSS to Nginx `/guacamole/`, which proxies to local `guacamole` -> `guacd`. *(Note: Docker built-in `HEALTHCHECK` shows `unhealthy` only because it probes `127.0.0.1:4822` instead of `172.17.0.1:4822`; live SSH WSS tunnel verified working.)* |
| **Terraform (`v1.17.3`) & Automation** | Local CLI binary (`/usr/bin/terraform`), `az` `2.94.1`, `.NET 10.0.405` | None (no local HTTP state/UI server running) | **No** *(CLI tool; no web server)* | Outbound API/provider calls use TLS HTTPS (`https://registry.terraform.io` `HTTP_200`, `https://management.azure.com` `HTTP_400` unauth); `terraform init` & `terraform validate` verified passing; zero exposed `.tfstate` files found across `/home`, `/opt`, `/var/lib/jenkins` |
| **Docker Engine (`29.1.3`) & `containerd`** | Unix socket `/var/run/docker.sock` (`0660 root:docker`), `127.0.0.1:41727` (`containerd`) | None (no TCP `2375`/`2376`, no Portainer/Web UI) | **No** *(Local socket only; must NOT be exposed over HTTP/S without mTLS)* | Controlled strictly via root/`docker`-group Unix socket permissions; zero network Docker API listeners |
| **PostgreSQL (`16.16`)** | `127.0.0.1:5432` | None (local DB wire protocol) | **No** *(Database protocol, not HTTP)* | Bound strictly to `127.0.0.1`, `scram-sha-256` local authentication, unreachable from external network |
| **Mattermost Calls Plugin (`plugin-linux-am`)** | `0.0.0.0:8443` | None (RTC/media signaling listener) | **No** *(Blocked externally by policy)* | Intentionally kept blocked externally by Azure NSG and Ubuntu `ufw` per assignment security rule |
| **OpenSSH (`sshd`)** | `0.0.0.0:22`, `[::]:22`, `127.0.0.1:6010` (loopback forwarding) | None (SSH protocol) | **No** *(SSH encrypted transport)* | Scoped in Azure NSG exclusively to trainer CIDR (`allow-ssh-trainer` Priority `108`) + internal loopback access from Guacamole |
| **`systemd-resolved`** | `127.0.0.53:53`, `127.0.0.54:53` | None (local stub DNS) | **No** | Loopback DNS resolution only |

> **Additional Discovery Conclusion:** Zero additional web dashboards, databases-over-HTTP, Docker GUIs (Portainer/cAdvisor/Yacht), Grafana/Prometheus, MinIO, or Terraform Enterprise/HTTP state servers exist on `shared-jenkins`. All web-facing applications on the host are covered by Nginx `:80` and `:443`.
