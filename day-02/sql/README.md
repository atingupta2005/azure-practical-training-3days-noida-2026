# Day 2 SQL & Blob Sample Data

Database migration, idempotent QA data reset, RBAC template, and Blob payload files for `M05`.

| File | How It Works Behind the Scenes |
|---|---|
| `01-migrate.sql` | Idempotent SQL script (`IF OBJECT_ID('dbo.Orders') IS NULL CREATE TABLE...`) so repeated runs safely create `dbo.Orders` once without failing. |
| `02-reset.sql` | Deletes/resets rows inside `dbo.Orders` and inserts deterministic QA baseline data (`101 Ready`, `102 Pending`) so automated `smoke.py` runs never depend on prior manual edits. |
| `03-app-access.template.sql` | Trainer/reference SQL script creating the Entra external user (`CREATE USER [<app>] FROM EXTERNAL PROVIDER`) and assigning least-privilege `db_datareader` and `db_datawriter` (never `db_owner` or SQL passwords). |
| `proof.txt` | Text document (`orderdesk-document-ok`) uploaded to private Blob container `orders-docs` and fetched by `OrderDesk V3` `/api/document` via Managed Identity. |
