# Mattermost Workspace Configuration

**URL (HTTPS):** `https://azurelinuxvm.centralindia.cloudapp.azure.com/chat/`  
**URL (HTTP preserved):** `http://azurelinuxvm.centralindia.cloudapp.azure.com/chat/`  
**Team / Workspace:** `ATT`

---

## 1. Core Settings Observed

- **Package:** Native Ubuntu `mattermost` `12.2.1` running on `127.0.0.1:8065` behind Nginx reverse proxy.
- **Base Subpath:** Configured via `ServiceSettings.SiteURL = https://azurelinuxvm.centralindia.cloudapp.azure.com/chat`.
- **Dual-Protocol Compatibility:** Nginx exposes both `:80` (`HTTP`) and `:443` (`HTTPS`) without HTTP-to-HTTPS redirection; `ServiceSettings.AllowCorsFrom` includes both origins so legacy HTTP bookmarks and new HTTPS links both work.
- **WebSocket Support:** Nginx passes `Upgrade` and `Connection "upgrade"` headers on `/chat/` and `/chat/api/v4/websocket` (`HTTP/1.1 101 Switching Protocols` verified on both HTTP and HTTPS).
- **Database:** Local PostgreSQL `16.16` (`127.0.0.1:5432`).
- **Edition:** Unlicensed (`licenses` table row count = `0`).

---

## 2. Preserved Components

- Team `ATT` retained unchanged.
- Existing plugins (`com.github.matterpoll.matterpoll`, `com.mattermost.calls`, `mattermost-ai`, `playbooks`) preserved active.
- Existing 5 core channels (`announcements`, `classroom-discussion`, `doubts-questions`, `learning-resources`, `polls`) retained with all prior messages intact.
- Existing administrator (`atingupta2005`) and 20 participant accounts (`user01`–`user20`) preserved with zero password resets or privilege escalations.
