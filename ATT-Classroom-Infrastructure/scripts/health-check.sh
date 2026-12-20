#!/usr/bin/env bash
# Read-only classroom health check script (run on shared-jenkins or remotely for HTTP checks).
# Mirrors /opt/att-ops/health-check.sh on shared-jenkins; never exposes secrets.
set -euo pipefail

FQDN="azurelinuxvm.centralindia.cloudapp.azure.com"

echo "=== ATT Classroom Read-Only Health Check ==="
date -u

if command -v systemctl >/dev/null 2>&1 && systemctl is-enabled nginx >/dev/null 2>&1; then
  echo "--- Local Systemd Units ---"
  for svc in nginx jenkins mattermost postgresql docker certbot.timer; do
    printf "  %-16s: %s\n" "$svc" "$(systemctl is-active "$svc" 2>/dev/null || echo 'unknown')"
  done

  echo "--- Docker Containers ---"
  docker ps --format "  {{.Names}}: {{.Status}}" 2>/dev/null || echo "  docker unavailable"

  echo "--- PostgreSQL Readiness ---"
  pg_isready -h 127.0.0.1 -p 5432 || true

  echo "--- Disk & Memory ---"
  df -h / | awk 'NR==2 {printf "  root_disk=%s used (%s avail)\n", $5, $4}'
  free -m | awk '/Mem:/ {printf "  mem_avail=%s MiB / %s MiB\n", $7, $2} /Swap:/ {printf "  swap_used=%s MiB / %s MiB\n", $3, $2}'
fi

echo "--- HTTP & HTTPS Endpoint Status ---"
for scheme in http https; do
  for path in "/" "/guacamole/" "/chat/api/v4/system/ping"; do
    code=$(curl -sS -o /dev/null -w "%{http_code}" --max-time 8 "${scheme}://${FQDN}${path}" || echo "ERR")
    printf "  %-55s -> HTTP %s\n" "${scheme}://${FQDN}${path}" "$code"
  done
done
