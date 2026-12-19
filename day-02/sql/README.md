# Day 2 SQL & Blob Sample Data

Database migration, reset, and Blob upload files for M05.

| File | Purpose |
|---|---|
| `01-migrate.sql` | Creates the `Orders` table and seeds initial rows |
| `02-reset.sql` | Resets `Orders` test data to known baseline (`101 Ready`, `102 Pending`) |
| `03-app-access.template.sql` | Grants `db_datareader`/`db_datawriter` to the App Service managed identity |
| `proof.txt` | Sample document uploaded to Blob Storage and read by `/api/document` |
