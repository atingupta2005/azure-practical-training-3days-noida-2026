# Day 2 Terraform

Infrastructure-as-Code configuration for provisioning an isolated QA App Service environment (`M07`).

| File | Purpose |
|---|---|
| `main.tf` | Root Terraform configuration calling the `qa` module |
| `modules/qa/main.tf` | Reusable QA App Service & settings module |
| `learner.auto.tfvars.example` | Blank template variable file (copy to `learner.auto.tfvars`) |
| `grp01.tfvars.example`–`grp04.tfvars.example` | Pre-filled non-secret group variable files (RG, per-group region, and QA App name) |
| `check_plan.py` | Guard script that validates the saved Terraform plan before `apply` |
