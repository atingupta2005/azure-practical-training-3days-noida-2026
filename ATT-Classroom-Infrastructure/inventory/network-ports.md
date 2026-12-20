# Network Ports & Firewall Matrix (`shared-jenkins-nsg` + `ufw`)

## Post-Hardening Azure NSG (`shared-jenkins-nsg`) & UFW Rules

| Port / Proto | Service | Bind Address | Publicly Reachable? | Rule / Status |
|---|---|---|---|---|
| **80 / TCP** | Nginx HTTP | `0.0.0.0:80` | **Yes** (`allow-http-80` Priority `100`, UFW allow `80/tcp`) | **PASS** — Preserves all HTTP routes without redirect |
| **443 / TCP** | Nginx HTTPS | `0.0.0.0:443` | **Yes** (`allow-https-443` Priority `105`, UFW allow `443/tcp`) | **PASS** — Added Let's Encrypt TLS `1.2` / `1.3` |
| **22 / TCP** | OpenSSH | `0.0.0.0:22` | **Scoped** (`allow-ssh-trainer` Priority `108` single trainer IP `/32`) | **PASS** — Scoped away from internet; UFW `22/tcp` allowed |
| **4822 / TCP** | `guacd` | `172.17.0.1:4822` | **No** (`docker0` internal only; blocked externally by NSG + UFW) | **PASS** — Remediated from initial `0.0.0.0:4822` + `port-all` exposure |
| **8443 / TCP** | Mattermost Calls | `0.0.0.0:8443` | **No** (Blocked externally by NSG + UFW `default deny`) | **PASS** — Closed to public internet |
| **8080 / TCP** | Jenkins | `[::ffff:127.0.0.1]:8080` | **No** | Loopback only |
| **8081 / TCP** | Guacamole | `127.0.0.1:8081` | **No** | Loopback only |
| **8065 / TCP** | Mattermost | `127.0.0.1:8065` | **No** | Loopback only |
| **5432 / TCP** | PostgreSQL | `127.0.0.1:5432` | **No** | Loopback only |
| **6010 / TCP** | `sshd` X11 forwarding | `127.0.0.1:6010` / `[::1]:6010` | **No** | Loopback only |
| **41727 / TCP** | `containerd` | `127.0.0.1:41727` | **No** | Loopback internal runtime API only |
| **53 / TCP+UDP** | `systemd-resolved` | `127.0.0.53:53`, `127.0.0.54:53` | **No** | Local DNS stub resolver only |
| **Unix Socket** | `dockerd` | `/var/run/docker.sock` (`0660 root:docker`) | **No** | Local socket only (`2375`/`2376` disabled) |
