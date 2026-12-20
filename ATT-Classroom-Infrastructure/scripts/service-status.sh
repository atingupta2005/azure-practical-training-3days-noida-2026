#!/usr/bin/env bash
# Read-only systemd, PostgreSQL, and Docker service status check (run on shared-jenkins).
set -euo pipefail

echo "=== Systemd Services ==="
for unit in nginx jenkins mattermost postgresql docker ufw certbot.timer; do
  active=$(systemctl is-active "$unit" 2>/dev/null || echo "inactive")
  enabled=$(systemctl is-enabled "$unit" 2>/dev/null || echo "unknown")
  printf "%-16s active=%-10s enabled=%s\n" "$unit" "$active" "$enabled"
done

echo ""
echo "=== Docker Containers (Guacamole) ==="
docker ps --format "table {{.Names}}\t{{.Image}}\t{{.Status}}\t{{.Ports}}"

echo ""
echo "=== Listening TCP Sockets (Loopback & Public) ==="
ss -tlnp | awk 'NR==1 || /:(22|80|443|4822|5432|8065|8080|8081)\b/'
