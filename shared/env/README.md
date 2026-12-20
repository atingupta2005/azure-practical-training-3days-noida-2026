# Shared Environment Helpers

PowerShell environment templates and target checks used in Days 2 and 3.

| File | Purpose |
|---|---|
| `learner-day01.template.ps1` | Blank template for Day 1 target variables (App Service, RG, storage) |
| `learner-days-2-and-3.template.ps1` | Blank template for Day 2/3 variables (SQL, Key Vault, QA App URL) |
| `learner-day01.grp01.ps1`–`grp04.ps1` | Pre-filled non-secret Day 1 configs for Groups 1–4 (`$Subscription`/`$Tenant` fetched from active `az` context) |
| `learner-days-2-and-3.grp01.ps1`–`grp04.ps1` | Pre-filled non-secret Day 2/3 configs for Groups 1–4 (Storage, SQL, Key Vault, `$QaApp`, `$QaRegion`) |
| `Test-Day01Target.ps1` | Verifies Day 1 target context before M05/M06 writes |
| `Test-QATarget.ps1` | Verifies Day 2/3 QA App target context after M07 provisioning |
