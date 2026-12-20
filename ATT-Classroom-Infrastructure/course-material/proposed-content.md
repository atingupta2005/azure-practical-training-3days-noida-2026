# Published & Template Classroom Content (`ATT`)

> **Status (2026-12-20):** With trainer approval, the Course Welcome Message, Communication Guidelines, 3-Day Schedule (`#announcements`), Lab Setup Quick-Card (`#doubts-questions`), Repository References (`#learning-resources`), and Day 1 Morning Readiness Poll (`#polls`) have been published in Mattermost. The `M02` mid-module poll and End-of-Day feedback poll templates below remain ready for live class triggers.

---

## 1. Draft Course Welcome Message (`#announcements`)

```markdown
Welcome to **Azure Practical Training (3 Days · 21 Hours)**!

We are working together in **4 groups of 5**:
- Group 1: `user01`–`user05` (`#group-01`)
- Group 2: `user06`–`user10` (`#group-02`)
- Group 3: `user11`–`user15` (`#group-03`)
- Group 4: `user16`–`user20` (`#group-04`)

**Important Classroom Links (HTTPS Enabled):**
- Azure Portal (use **Incognito / InPrivate `Ctrl+Shift+N`**): https://portal.azure.com
- Mattermost Chat: https://azurelinuxvm.centralindia.cloudapp.azure.com/chat/
- Apache Guacamole Terminal: https://azurelinuxvm.centralindia.cloudapp.azure.com/guacamole/
- Jenkins CI/CD (Day 2 & Day 3): https://azurelinuxvm.centralindia.cloudapp.azure.com/

Use `#doubts-questions` whenever you hit an error or need trainer assistance!
```

---

## 2. Draft Classroom Communication Guidelines (`#announcements` or Pinned Post)

1. Keep `#announcements` clear for schedules and official updates — post all questions and troubleshooting screenshots inside `#doubts-questions`.
2. Use your private team channel (`#group-01` .. `#group-04`) to agree on who is **Active Lead** before running shared `create`, `deploy`, or `terraform apply` steps.
3. **Never paste passwords, access tokens, or `.env`/private credentials** into any Mattermost channel or Git commit.

---

## 3. Draft Daily Schedule Summary (`#announcements`)

- **Day 1 (7h):** Morning readiness check -> `M01` Azure Fundamentals (1h) -> `M02` Networking (1.5h) -> Lunch -> `M03` Identity & Access (1.5h) -> `M04` App Hosting (`v1`/`v2`/rollback, App Service & IIS, 3h).
- **Day 2 (7h):** `M05` Blob Storage & Azure SQL (`OrderDesk V3`, 2h) -> `M06` Key Vault & Config (1h) -> Lunch -> `M07` Terraform QA Provisioning (2h) -> `M08` Jenkins CI/CD Quality Gate (2h).
- **Day 3 (7h):** `M09` Testing & Load QA (`smoke.py`, `ui.py`, `load.py`, 2h) -> `M10` App Insights & KQL (2h) -> Lunch -> `M11` Security & Resilience (1h) -> `M12` End-to-End Release Capstone (`GO/HOLD`, 2h).

---

## 4. Draft Lab Setup & Troubleshooting Quick-Card (`#doubts-questions` / `#learning-resources`)

- **Browser account conflict in Azure Portal:** Always open an **Incognito / InPrivate** window (`Ctrl+Shift+N`) before signing in with `userXX@attt21.onmicrosoft.com`.
- **Copy/paste inside Azure Bastion (`userXX-vm`, `shared-probe`, `grp0X-iis`):** Click the **`>>`** chevron on the left edge of the Bastion tab, paste into the clipboard box, then right-click/Ctrl+V inside the VM.
- **Copy/paste inside Apache Guacamole:** Press **`Ctrl+Alt+Shift`** to toggle the left clipboard drawer.
- **TLS warning if using IP address:** Always use `https://azurelinuxvm.centralindia.cloudapp.azure.com/...` instead of `https://20.219.142.167/...` (or use `http://20.219.142.167/...` for plain HTTP).

---

## 5. Draft Poll Questions for `#polls` (Ready for `/poll`)

- **Morning Check:** `/poll "Day 1 readiness check: Can you log into Azure Portal (Incognito), Cloud Shell, and Bastion/Guacamole?" "All working" "Cloud Shell issue" "Bastion/VM issue" "Need trainer help"`
- **Mid-Module Check (`M02`):** `/poll "Have you verified Resolve-DnsName + TCP 80 + HTTP 200 on shared-probe?" "Passed cleanly" "Still testing" "Blocked by NSG"`
- **End of Day Feedback:** `/poll "How was today's pace across M01-M04?" "Just right" "Slightly fast" "Too slow" --anonymous`

---

## 6. Draft End-of-Course Wrap-Up Note (`#learning-resources`)

- Before logging off on Day 3, confirm your group's final **GO/HOLD** evidence is recorded and push only non-secret notes (never credentials or secret files).
- Mattermost channels and `#learning-resources` remain readable over both HTTP and HTTPS during training hours.
