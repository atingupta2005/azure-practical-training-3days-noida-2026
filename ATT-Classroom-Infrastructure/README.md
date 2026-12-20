# ATT Classroom Infrastructure

Operational documentation, security hardening records, Mattermost classroom configuration, course mapping, and read-only health-check tooling for the shared Azure Ubuntu VM (`shared-jenkins` / `azurelinuxvm.centralindia.cloudapp.azure.com`).

> **Security Rule:** Zero plaintext passwords, tokens, private keys, or session cookies are stored in this directory. See [security/credential-storage-guide.md](security/credential-storage-guide.md) and [inventory/credential-inventory.md](inventory/credential-inventory.md) for non-secret references.

## Directory Layout
- [PROJECT_STATUS.md](PROJECT_STATUS.md) — Current implementation phase and validation gate tracker.
- [inventory/](inventory/server-inventory.md) — Server, services, [service-to-URL mapping](inventory/service-url-mapping.md), network ports, Nginx routes, Mattermost workspace, and sanitized credential inventory.
- [reports/](reports/initial-audit.md) — Phase 1 baseline audit, security/performance assessments, course review, implementation log, and 5-pass validation report.
- [scripts/](scripts/health-check.sh) — Read-only verification scripts (`health-check.sh`, `service-status.sh`, `nginx-validation.sh`, `tls-check.sh`) and MCQ CSV poll helper ([scripts/csv-to-matterpoll.py](scripts/csv-to-matterpoll.py)).
- [mattermost/](mattermost/workspace-configuration.md) — Workspace setup, group channels (`group-01`–`group-04`), permissions/edition notes, plugins, and participant guide.
- [course-material/](course-material/course-map.md) — Azure 3-Day Training course structure mapped to Mattermost channels + draft welcome/poll/FAQ content.
- [security/](security/credential-storage-guide.md) — Secret storage policy, PostgreSQL/config backup procedures, and rollback runbooks.
