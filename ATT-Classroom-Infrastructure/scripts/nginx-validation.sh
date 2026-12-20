#!/usr/bin/env bash
# Read-only Nginx configuration syntax and route check (run on shared-jenkins).
set -euo pipefail

echo "=== Nginx Syntax Validation ==="
nginx -t

echo ""
echo "=== Enabled Virtual Hosts ==="
ls -la /etc/nginx/sites-enabled/

echo ""
echo "=== Proxy & TLS Summary ==="
grep -nE "listen |server_name |location |proxy_pass |ssl_certificate|ssl_protocols|client_max_body_size" /etc/nginx/sites-available/jenkins || true
