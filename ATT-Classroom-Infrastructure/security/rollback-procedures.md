# Rollback Procedures

All infrastructure changes on `shared-jenkins` were performed with pre-change backups so every component can be restored cleanly without affecting data.

---

## 1. Roll Back Nginx TLS / HTTPS Configuration (Revert to HTTP-Only `:80`)

```bash
# Restore pre-TLS Nginx site config & main nginx.conf
cp /root/backups/pre-https-*/jenkins /etc/nginx/sites-available/jenkins
cp /root/backups/pre-https-*/nginx.conf /etc/nginx/nginx.conf
nginx -t && systemctl reload nginx
```

> **Optional Mattermost `SiteURL` revert:** Restore `/opt/mattermost/config/config.json` from the same `pre-https-*` backup and run `systemctl restart mattermost`.

---

## 2. Roll Back Guacamole Container & File Permission Hardening

If Guacamole stops reading `user-mapping.xml` or reaching `guacd`:

```bash
# Restore original user-mapping.xml permissions from baseline backup
cp -p /root/backups/baseline-20261220-090329/user-mapping.xml /etc/guacamole/user-mapping.xml
# Recreate guacamole container referencing original bind mount if needed, then verify:
curl -sS -o /dev/null -w "%{http_code}\n" http://127.0.0.1:8081/guacamole/
```

---

## 3. Roll Back UFW Firewall Rules

```bash
# Disable UFW immediately if local firewall blocks unexpected internal traffic (Azure NSG stays active):
ufw disable
# Or restore prior UFW ruleset:
cp /root/backups/baseline-20261220-090329/ufw-* /etc/ufw/
ufw reload
```

---

## 4. Roll Back Azure NSG Rules (via Azure CLI)

Because the wide-open `port-all` rule (`priority 110`) was removed for security, normal classroom traffic uses explicit rules `allow-http-80` (`100`), `allow-https-443` (`105`), and `allow-ssh-trainer` (`108`). Do **not** restore `0.0.0.0/0` `*` any-port rules; instead add explicit destination-port rules in `shared-net-rg / shared-jenkins-nsg` if a new approved port is ever required.

---

## 5. Roll Back Swap File (If Required)

```bash
swapoff /swapfile
sed -i '\|/swapfile|d' /etc/fstab
rm -f /swapfile
```
