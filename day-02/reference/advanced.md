# Day 2 advanced practice (trainer-controlled)
Use an isolated clone; verify target and recovery before running.

## A05: wrong database target
Trainer clones V3 with an intentionally nonexistent training DB name. Learner checks `/health` versus `/api/orders`, inspects logs and identifies connection target mismatch. Restore original known-good connection via protected settings; rerun smoke. Never display credentials or alter shared SQL server.

## A06: reference diagnosis
Trainer supplies two screenshots or cloned apps: absent setting and unresolved reference. Learner distinguishes both by portal reference status and `/api/config`. Restore known-good reference; confirm HTTP 200. Do not change shared RBAC.

## A07: plan-only drift
On an isolated learner copy, compare existing state to portal tags, run `terraform plan` and explain proposed changes. Do not apply, import, force-unlock or edit state. Discard plan securely.

## A08: missing artifact
Use a cloned job with an invalid artifact path. Run only the build/test stage without deployment credentials. Identify failure in log, restore path, repeat build and verify ZIP. Never deploy from clone.

## A07 (Bonus): Inspect Terraform Outputs & Plan JSON
In `day-02/terraform/`:
1. Run `terraform output` to print the saved `qa_url` without modifying Azure resources.
2. Run `terraform show -json qa.tfplan | python -m json.tool | Select-Object -First 40` to inspect how Terraform represents planned resource changes (`create`, `no-op`, `update`).
