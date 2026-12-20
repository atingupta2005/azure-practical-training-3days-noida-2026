# Assessment Map

---

## 1. Practical & Lab Assessments (Embedded in Modules)

| Assessment Component | Module(s) | Evaluation Criteria | Source |
| --- | --- | --- | --- |
| **Module Checkpoint & Evidence Logs** | `M01`–`M12` | Group Active Lead + peer verification captured per day in `day-01/reference/`, `day-02/reference/evidence.md`, `day-03/reference/evidence.md` | `day-01/`–`day-03/README.md` |
| **M08 Negative Quality Gate** | `M08` | Pipeline must reject deployment when `FAIL_GATE=true` is injected (`Jenkins`) | `day-02/README.md` |
| **M12 End-to-End Capstone** | `M12` | Deploy release, run regression (`smoke.py` + `ui.py`), diagnose injected fault via KQL/Portal, fix or roll back, issue evidence-backed **GO** or **HOLD** | `day-03/README.md` |

---

## 2. Trainer-Only Verbal / Poll MCQ Bank

- **Location (trainer-only):** `_trainer-prep/mcq-question-bank.csv` (kept outside participant delivery steps).
- **Schema confirmed:** Scenario-based MCQs indexed by module, day, and complexity level with options, answer, and justification.
- **Classroom Matterpoll Integration Note:** Matterpoll `1.10.0` (`/poll` in `#polls`) does **not** natively import CSV files. Polls must be triggered via `/poll` in `#polls` or through a separate approved API helper (out of scope unless explicitly requested).
