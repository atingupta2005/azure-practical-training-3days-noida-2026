# Nginx Routing & TLS Configuration

Configuration file: `/etc/nginx/sites-available/jenkins` (symlinked in `/etc/nginx/sites-enabled/jenkins`), global `/etc/nginx/nginx.conf`.

## Routing Map (HTTP `:80` and HTTPS `:443`)

| External Path | Backend Target | Protocol / Upgrade Headers | Size Limit |
|---|---|---|---|
| `/.well-known/acme-challenge/` *(Port 80)* | `/var/www/html` | Static ACME HTTP-01 verification | Default |
| `/guacamole/` | `http://127.0.0.1:8081/guacamole/` | HTTP/1.1, `Upgrade`, `Connection`, `Host $http_host`, `X-Forwarded-Proto $scheme`, `proxy_buffering off` | `100M` |
| `/chat` | `301` → `/chat/` *(HTTP stays HTTP; HTTPS stays HTTPS)* | Canonical subpath redirect | — |
| `/chat/` | `http://127.0.0.1:8065` | HTTP/1.1, `Upgrade`, `Connection "upgrade"`, `Host $http_host`, `X-Forwarded-Proto $scheme`, `3600s` timeouts | `100M` |
| `/` | `http://127.0.0.1:8080` | HTTP/1.1, `Host $http_host`, `X-Forwarded-Proto $scheme`, `X-Forwarded-Port $server_port`, buffering off | `100M` |

## TLS Details
- **Global Protocols:** `TLSv1.2 TLSv1.3` (legacy `TLSv1` and `TLSv1.1` removed from `/etc/nginx/nginx.conf`).
- **Certificate Paths:** `/etc/letsencrypt/live/azurelinuxvm.centralindia.cloudapp.azure.com/fullchain.pem` & `privkey.pem`.
- **Direct Public IP (`https://20.219.142.167/`):** Browser TLS hostname validation requires the FQDN `azurelinuxvm.centralindia.cloudapp.azure.com` because Let's Encrypt DV certificates bind to DNS names rather than ephemeral/public IPv4 literals. Use `https://azurelinuxvm.centralindia.cloudapp.azure.com/...` for TLS or `http://20.219.142.167/...` / `http://azurelinuxvm.centralindia.cloudapp.azure.com/...` for HTTP.
