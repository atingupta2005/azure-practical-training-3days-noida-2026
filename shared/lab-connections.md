# Student Lab Connections, Login IDs & URLs (Days 1–3)

This guide lists **every classroom URL, login ID, resource name, and connection method** across Days 1–3.

> **Where Do You Get Passwords?**
> No passwords or secrets are ever stored in GitHub. Your trainer distributes your personal initial passwords separately in class (from the trainer's local file `_trainer-prep/student-master-lab-sheet.md` / `_trainer-prep/student-master-lab-sheet.csv`).

---

## 1. Classroom URLs & Browser Portals

| Service / Tool | URL | Port / Protocol | Login ID Format | Notes & Copy/Paste Shortcut |
|---|---|---|---|---|
| **Azure Portal** | `https://portal.azure.com` | HTTPS (`443`) | `user01@attt21.onmicrosoft.com` .. `user20@attt21.onmicrosoft.com` | Always open in an **Incognito / InPrivate window** (`Ctrl+Shift+N`) |
| **Azure Cloud Shell** | Inside Azure Portal top bar (`>_` icon) | HTTPS (`443`) | Uses active Portal login | Choose **PowerShell**; run `git clone`, `az`, `terraform`, `python` |
| **GitHub Course Repo** | `https://github.com/atingupta2005/azure-practical-training-3days-noida-2026` | HTTPS (`443`) | Public read | Bookmark `day-01/`, `day-02/`, `day-03/`, and `shared/` |
| **Apache Guacamole** *(Linux Terminal & VM RDP)* | `https://azurelinuxvm.centralindia.cloudapp.azure.com/guacamole/` *(or `http://20.219.142.167/guacamole/`)* | HTTPS (`443`) / HTTP (`80`) | `user01` .. `user20` | Press **`Ctrl+Alt+Shift`** to open the clipboard drawer |
| **Jenkins CI/CD** *(Day 2 `M08`, Day 3 `M12`)* | `https://azurelinuxvm.centralindia.cloudapp.azure.com/` *(or `http://20.219.142.167/`)* | HTTPS (`443`) / HTTP (`80`) | Trainer / classroom pipeline access | Shared CI/CD server (`shared-jenkins`) |
| **Mattermost Chat** *(Classroom Q&A & Polls)* | `https://azurelinuxvm.centralindia.cloudapp.azure.com/chat/` *(or `http://20.219.142.167/chat/`)* | HTTPS (`443`) / HTTP (`80`) | `user01` .. `user20` | Team `ATT` (`#doubts-questions`, `#polls`, `#group-01`–`04`) |
| **Azure Bastion** *(All Windows VMs)* | Azure Portal → **Virtual machines** → VM → **Connect → Bastion** | HTTPS (`443`) | `labadmin` | Click the left **`>>`** chevron to paste commands into the VM |

---

## 2. Student Login IDs & Dedicated VMs (`user01` – `user20`)

Every student receives an Entra account, a Guacamole account, and a dedicated Bastion-only Windows VM (`labadmin`). Password distribution is handled separately by your trainer.

| User | Group (Role) | Azure AD Login | Guacamole Login | Dedicated Windows VM | VM RG & Region | VM Admin User |
|---|---|---|---|---|---|---|
| `user01` | Group 1 (Member 1) | `user01@attt21.onmicrosoft.com` | `user01` | `user01-vm` | `grp01-vms-rg` (`eastus2`) | `labadmin` |
| `user02` | Group 1 (Member 2) | `user02@attt21.onmicrosoft.com` | `user02` | `user02-vm` | `grp01-vms-rg` (`eastus2`) | `labadmin` |
| `user03` | Group 1 (Member 3) | `user03@attt21.onmicrosoft.com` | `user03` | `user03-vm` | `grp01-vms-rg` (`eastus2`) | `labadmin` |
| `user04` | Group 1 (Member 4) | `user04@attt21.onmicrosoft.com` | `user04` | `user04-vm` | `grp01-vms-rg` (`eastus2`) | `labadmin` |
| `user05` | Group 1 (Member 5) | `user05@attt21.onmicrosoft.com` | `user05` | `user05-vm` | `grp01-vms-rg` (`eastus2`) | `labadmin` |
| `user06` | Group 2 (Member 1) | `user06@attt21.onmicrosoft.com` | `user06` | `user06-vm` | `grp02-vms-rg` (`eastus2`) | `labadmin` |
| `user07` | Group 2 (Member 2) | `user07@attt21.onmicrosoft.com` | `user07` | `user07-vm` | `grp02-vms-rg` (`eastus2`) | `labadmin` |
| `user08` | Group 2 (Member 3) | `user08@attt21.onmicrosoft.com` | `user08` | `user08-vm` | `grp02-vms-rg` (`eastus2`) | `labadmin` |
| `user09` | Group 2 (Member 4) | `user09@attt21.onmicrosoft.com` | `user09` | `user09-vm` | `grp02-vms-rg` (`eastus`) | `labadmin` |
| `user10` | Group 2 (Member 5) | `user10@attt21.onmicrosoft.com` | `user10` | `user10-vm` | `grp02-vms-rg` (`eastus`) | `labadmin` |
| `user11` | Group 3 (Member 1) | `user11@attt21.onmicrosoft.com` | `user11` | `user11-vm` | `grp03-vms-rg` (`westus2`) | `labadmin` |
| `user12` | Group 3 (Member 2) | `user12@attt21.onmicrosoft.com` | `user12` | `user12-vm` | `grp03-vms-rg` (`westus2`) | `labadmin` |
| `user13` | Group 3 (Member 3) | `user13@attt21.onmicrosoft.com` | `user13` | `user13-vm` | `grp03-vms-rg` (`westus2`) | `labadmin` |
| `user14` | Group 3 (Member 4) | `user14@attt21.onmicrosoft.com` | `user14` | `user14-vm` | `grp03-vms-rg` (`westus2`) | `labadmin` |
| `user15` | Group 3 (Member 5) | `user15@attt21.onmicrosoft.com` | `user15` | `user15-vm` | `grp03-vms-rg` (`westus2`) | `labadmin` |
| `user16` | Group 4 (Member 1) | `user16@attt21.onmicrosoft.com` | `user16` | `user16-vm` | `grp04-vms-rg` (`westus2`) | `labadmin` |
| `user17` | Group 4 (Member 2) | `user17@attt21.onmicrosoft.com` | `user17` | `user17-vm` | `grp04-vms-rg` (`westus2`) | `labadmin` |
| `user18` | Group 4 (Member 3) | `user18@attt21.onmicrosoft.com` | `user18` | `user18-vm` | `grp04-vms-rg` (`westus2`) | `labadmin` |
| `user19` | Group 4 (Member 4) | `user19@attt21.onmicrosoft.com` | `user19` | `user19-vm` | `grp04-vms-rg` (`westus2`) | `labadmin` |
| `user20` | Group 4 (Member 5) | `user20@attt21.onmicrosoft.com` | `user20` | `user20-vm` | `grp04-vms-rg` (`westus2`) | `labadmin` |

---

## 3. Group Targets, App URLs & Database Logins (`grp01` – `grp04`)

| Resource | Group 1 (`user01`–`05`) | Group 2 (`user06`–`10`) | Group 3 (`user11`–`15`) | Group 4 (`user16`–`20`) |
|---|---|---|---|---|
| **Resource Group** | `grp01-rg` | `grp02-rg` | `grp03-rg` | `grp04-rg` |
| **IIS Target VM (`labadmin`)** | `grp01-iis` (`10.40.11.4`) | `grp02-iis` (`10.40.12.4`) | `grp03-iis` (`10.40.13.4`) | `grp04-iis` (`10.40.14.4`) |
| **Private DNS Hostname** | `grp01-iis.training.internal` | `grp02-iis.training.internal` | `grp03-iis.training.internal` | `grp04-iis.training.internal` |
| **Day 1–2 App URL** | `https://grp01-nd26-app.azurewebsites.net` | `https://grp02-nd26-app.azurewebsites.net` | `https://grp03-nd26-app.azurewebsites.net` | `https://grp04-nd26-app.azurewebsites.net` |
| **Storage Account** | `grp01nd26st` | `grp02nd26st` | `grp03nd26st` | `grp04nd26st` |
| **Key Vault** | `grp01-nd26-kv` | `grp02-nd26-kv` | `grp03-nd26-kv` | `grp04-nd26-kv` |
| **Azure SQL Server (`sqladmin`)** | `grp01-nd26-sql` / `orderdeskdb` | `grp02-nd26-sql` / `orderdeskdb` | `grp03-nd26-sql` / `orderdeskdb` | `grp04-nd26-sql` / `orderdeskdb` |
| **App Insights** | `grp01-ai` | `grp02-ai` | `grp03-ai` | `grp04-ai` |
| **QA App URL (`M07`–`M12`)** | `https://grp01-nd26-qa.azurewebsites.net` (`centralindia`) | `https://grp02-nd26-qa.azurewebsites.net` (`eastus`) | `https://grp03-nd26-qa.azurewebsites.net` (`southeastasia`) | `https://grp04-nd26-qa.azurewebsites.net` (`uksouth`) |

- **Shared Client Test VM (`shared-probe`):** `10.40.2.4` inside `shared-net-rg` (`labadmin`, Bastion or Guacamole RDP).

---

## 4. Which Connection to Use Each Day

| Day | Modules | Primary Connections Used |
|---|---|---|
| **Day 1** | `M01`–`M04` | Azure Portal (Incognito) → Cloud Shell (`>_`) → Bastion / Guacamole RDP (`userXX-vm`, `shared-probe`, `grp0X-iis`) → `$AppUrl` |
| **Day 2** | `M05`–`M08` | Azure Portal (Storage/SQL/Key Vault) → Guacamole Linux Terminal (`https://azurelinuxvm.centralindia.cloudapp.azure.com/guacamole/`) → Jenkins (`https://azurelinuxvm.centralindia.cloudapp.azure.com/`) → `$QaUrl` |
| **Day 3** | `M09`–`M12` | Dedicated Windows VM (`userXX-vm` via Bastion/Guacamole for `ui.py`) → Cloud Shell / Guacamole (`smoke.py`, `load.py`) → App Insights KQL → Jenkins |
