# Mattermost Plugin Inventory

| Plugin ID | Display Name / Function | Version | Status | Notes |
| --- | --- | --- | --- | --- |
| `com.github.matterpoll.matterpoll` | Matterpoll | `1.10.0` | Active (`PASS`) | Enables `/poll` slash command and interactive voting buttons inside `#polls` and other channels |
| `com.mattermost.calls` | Calls | Preserved | Active | Voice/video plugin; UDP/TCP port `8443` intentionally remains closed externally per security baseline |
| `mattermost-ai` | Agents | Preserved | Active | Preinstalled plugin; preserved unchanged |
| `playbooks` | Playbooks | Preserved | Active | Preinstalled plugin; preserved unchanged |

> **CSV Poll Import Helper:** Matterpoll `1.10.0` does not natively bulk-import CSV files via UI upload. Use the standalone [scripts/csv-to-matterpoll.py](../scripts/csv-to-matterpoll.py) helper (`--dry-run` by default; `--execute` posts `/poll` commands from `_trainer-prep/mcq-question-bank.csv` via the Mattermost API using runtime credentials without storing passwords).
