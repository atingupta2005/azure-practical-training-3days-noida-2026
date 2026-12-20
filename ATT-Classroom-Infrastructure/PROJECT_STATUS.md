# Project Status — ATT Classroom Infrastructure

**Last Verified:** 2026-12-20 (`09:21 UTC`)  
**Host:** `shared-jenkins` (`azurelinuxvm.centralindia.cloudapp.azure.com` / `20.219.142.167`, `shared-net-rg`)

| Phase | Scope | Status | Notes |
| --- | --- | --- | --- |
| **Phase 1** | Read-only infrastructure discovery & audit | **PASS** | Baseline recorded; pre-change backups captured |
| **Phase 2** | Baseline functional verification | **PASS** | Jenkins, Guacamole, Mattermost, PostgreSQL confirmed working |
| **Phase 3** | Let's Encrypt HTTPS (`:443`) + HTTP (`:80`) preservation | **PASS** | No forced redirect; `TLSv1.3` active; `certbot renew --dry-run` verified |
| **Phase 4** | Sanitized credential inventory & storage rules | **PASS** | Zero secrets in repo; `.gitignore` and file permissions hardened |
| **Phase 5** | Mattermost workspace (`ATT`), 5 core channels, `group-01`–`group-04` | **PASS / WARNING** | All tests passed (`MM_ANNOUNCEMENTS_USER01_POST=ALLOWED_UNLICENSED_EDITION` documented) |
| **Phase 6** | Course material discovery & channel mapping | **PASS** | Aligned with `day-01/`–`day-03/` & `shared/lab-matrix.md` without modifying course files |
| **Phase 7** | Draft classroom guides, welcome, polls & FAQ | **PASS** | Saved in `course-material/proposed-content.md` for trainer review (not auto-posted) |
| **Phase 8** | Security hardening, swap, daily backups, read-only scripts | **PASS** | NSG `port-all` removed, UFW active, `guacd` -> `172.17.0.1:4822`, `user-mapping.xml` `0640` |
| **Phase 9** | Post-change live functional & compatibility tests | **PASS** | HTTP, HTTPS, authenticated APIs, uploads/downloads, `/poll` vote, WebSockets (`101`) verified |
| **Phase 10** | `ATT-Classroom-Infrastructure/` documentation deliverables | **PASS** | All inventory, report, script, Mattermost, course-material & security files created |
| **Phase 11** | Five-pass independent review | **PASS** | Functional, Security, Compatibility, Classroom Usability & Operational passes complete |
