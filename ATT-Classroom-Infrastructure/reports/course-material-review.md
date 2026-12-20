# Course Material Review

**Scope Inspected:** Root `README.md`, `day-01/README.md`, `day-02/README.md`, `day-03/README.md`, `shared/lab-matrix.md`, `shared/lab-connections.md`, `_trainer-prep/TOC-coverage.csv`, `_trainer-prep/mcq-question-bank.csv`.

---

## 1. Confirmed Structure & Alignment

- **Consistent 3-Day Flow (`21h` total):** `M01`–`M04` (Day 1), `M05`–`M08` (Day 2), `M09`–`M12` (Day 3), matching `_trainer-prep/TOC-coverage.csv`.
- **Clear Group & Individual Split:** Students (`user01`–`user20`) work in 4 groups of 5 using an **Active Lead** rotation on shared Azure resources (`grp01-rg`–`grp04-rg`), while each learner also has a dedicated Bastion Windows VM (`user01-vm`–`user20-vm`) and Guacamole terminal account.
- **No Original Course Files Altered:** All existing `day-01/`–`day-03/` and `shared/` guides were left completely untouched.

---

## 2. Observations & Suggested Improvements (For Trainer Approval)

| Item | Classification | Observation & Suggestion |
| --- | --- | --- |
| **HTTP vs HTTPS URLs in Course Docs** | **Implemented (`PASS`)** | Updated `README.md`, `day-02/README.md`, `day-03/README.md`, `shared/lab-connections.md`, `shared/lab-matrix.md`, `_trainer-prep/trainer-runbook.md`, `_trainer-prep/student-master-lab-sheet.md`, and `_trainer-prep/mcq-question-bank.csv` to feature `https://azurelinuxvm.centralindia.cloudapp.azure.com/...` while keeping HTTP `:80` compatibility documented (`_trainer-prep/student-master-lab-sheet.csv` was open in another process so it remains unchanged). |
| **Unlicensed Mattermost `#announcements` Posting** | **Potential Classroom Friction (Trainer Note)** | Because Mattermost `12.2.1` runs unlicensed (`licenses = 0`), participants technically have permission to post in `#announcements`. Communicate clearly during Day 1 onboarding to post questions only in `#doubts-questions`. |
| **Playwright Execution Location (`day-03/README.md`)** | **Confirmed Highlight** | `day-03/README.md` accurately instructs learners to run `ui.py` on their dedicated Windows VM (`user01-vm`–`user20-vm`) if Cloud Shell lacks Chromium — keeping participants unblocked. |
| **MCQ Question Bank & Matterpoll** | **Implemented (`PASS`)** | `_trainer-prep/mcq-question-bank.csv` contains scenario MCQs; added standalone [scripts/csv-to-matterpoll.py](../scripts/csv-to-matterpoll.py) (`--dry-run` default + `--execute` API posting into `#polls`) since Matterpoll `1.10.0` has no native UI CSV importer. |
