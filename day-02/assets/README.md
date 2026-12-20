# Day 2 Assets

Architecture, Portal, Guacamole, Terraform, and Jenkins visuals used in the Day 2 lab guide (`M05`–`M08`, 24 PNGs).

| File | Purpose |
|---|---|
| `guacamole-login.png` | Live Apache Guacamole 1.6.0 browser sign-in page (`user01`–`user20`) |
| `guacamole-terminal.png` | Live Apache Guacamole browser SSH terminal with `az`, `terraform`, and `.NET 10` |
| `m05-board.png` | Module 5 (Blob Storage & Azure SQL) architecture diagram |
| `portal-storage-orders-docs.png` | Annotated `grp01nd26st` **Storage browser** showing `orders-docs/proof.txt` (`M05`) |
| `portal-storage-upload-blob.png` | Annotated **Upload blob** panel (`Browse`, `Overwrite`, `Upload`) (`M05`) |
| `portal-sql-orderdeskdb.png` | Annotated `orderdeskdb` SQL Database **Overview** (`M05`) |
| `portal-sql-query-editor.png` | Annotated `orderdeskdb` **Query editor (preview)** login (`M05`) |
| `m05-v3-deploy-output.png` | Cloud Shell output of `wait_readiness.py`, `/api/orders`, and `/api/document` (`M05`) |
| `orderdesk-v3-dashboard.png` | Live browser screenshot of upgraded OrderDesk V3 interactive dashboard (`M05`) |
| `m06-board.png` | Module 6 (Key Vault & App Settings) workflow diagram |
| `portal-keyvault-secrets.png` | Annotated `grp01-nd26-kv` **Secrets** blade (`M06`) |
| `portal-keyvault-create-secret.png` | Annotated Key Vault **Create a secret** form (`M06`) |
| `portal-appservice-envvars.png` | Annotated `grp01-nd26-app` **Environment variables** (`M06`) |
| `portal-appservice-add-envvar.png` | Annotated **Add/Edit application setting** panel (`M06`) |
| `m06-config-503-recovery.png` | Output of missing Key Vault setting (`HTTP 503`) vs. restored (`HTTP 200` + `smoke.py`) (`M06`) |
| `m07-board.png` | Module 7 (Terraform QA provisioning) summary diagram |
| `terraform-flow.png` | Annotated Module 7 Terraform workflow (`tfvars` → `init` → `plan -out qa.tfplan` → `apply`) |
| `terraform-plan-output.png` | Annotated Cloud Shell screenshot of `terraform init`, `validate`, `plan`, and `check_plan.py` |
| `m07-terraform-apply.png` | Output of `check_plan.py` guard + `terraform apply qa.tfplan` creating `grp01-nd26-qa` (`M07`) |
| `m08-board.png` | Module 8 (Jenkins CI/CD quality gate) summary diagram |
| `jenkins-pipeline-flow.png` | Annotated Module 8 Jenkins 4-stage pipeline + `FAIL_GATE=true` block diagram |
| `jenkins-stage-view.png` | Annotated Jenkins Stage View showing passing build vs. `FAIL_GATE=true` skip |
| `jenkins-stage-view-live.png` | Live Jenkins Stage View on `shared-jenkins` (`#5` green vs. `#6` blocked) (`M08`) |
| `jenkins-console-live.png` | Live Jenkins Build `#5` console output (`PASS health, version, orders`, `SUCCESS`) (`M08`) |
