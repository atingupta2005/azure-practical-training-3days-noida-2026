#!/usr/bin/env bash
# Read-only TLS certificate, chain, and renewal readiness check.
set -euo pipefail

FQDN="azurelinuxvm.centralindia.cloudapp.azure.com"

echo "=== Live TLS Certificate (443) ==="
echo | openssl s_client -servername "$FQDN" -connect "${FQDN}:443" 2>/dev/null \
  | openssl x509 -noout -subject -issuer -dates

echo ""
echo "=== Certificate Transparency / Chain Verify ==="
curl -sSI --max-time 8 "https://${FQDN}/chat/" | head -n 5

if command -v certbot >/dev/null 2>&1 && [ "$(id -u)" -eq 0 ]; then
  echo ""
  echo "=== Certbot Certificates ==="
  certbot certificates
fi
