# Day 2 Quick Reference

- **Blob Storage:** Upload `proof.txt` to your group's private container (`orders-docs`) via Portal Storage Browser or `az storage blob upload --auth-mode login`.
- **Azure SQL:** Run `01-migrate.sql` (creates `dbo.Orders` if missing) and `02-reset.sql` (restores `101 Ready`, `102 Pending`) in Azure Portal → Query editor.
- **Managed Identity:** Gives your App Service tokens to read Azure SQL and Blob Storage without storing passwords in connection strings.
- **Key Vault Reference:** `@Microsoft.KeyVault(VaultName=<vault>;SecretName=training-marker)` lets App Service fetch secrets securely (watch for the green resolved checkmark in **Environment variables**).
- **Windows CLI Tip:** If setting App Settings that contain semicolons (`;`), pass them via a JSON file (`--settings "@appsettings.json"`).
- **Terraform (`M07`):**
  - `terraform init` — downloads the Azure provider and initializes `modules/qa`.
  - `terraform validate` — checks `.tf` syntax.
  - `terraform plan -out=qa.tfplan` — previews changes without deploying.
  - `check_plan.py` — verifies the saved plan targets only your assigned subscription, region, RG, and QA app name.
  - `terraform apply qa.tfplan` — creates your isolated QA App Service (`grp0X-nd26-qa`).
- **Jenkins (`M08`):** Builds `day-02/integrated-app/OrderDesk.csproj`, runs `shared/testing/smoke.py` locally in `stub` mode, and blocks QA deployment whenever `FAIL_GATE=true`.
