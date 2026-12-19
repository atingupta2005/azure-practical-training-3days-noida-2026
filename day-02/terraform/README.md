# Day 2 Terraform

Infrastructure-as-Code configuration for provisioning an isolated QA App Service environment (`M07`).

| File | Purpose |
|---|---|
| `main.tf` | Root Terraform configuration calling the `qa` module |
| `modules/qa/main.tf` | Reusable QA App Service & settings module |
| `learner.auto.tfvars.example` | Template variable file (copy to `learner.auto.tfvars`) |
| `check_plan.py` | Guard script that validates the saved Terraform plan before `apply` |
