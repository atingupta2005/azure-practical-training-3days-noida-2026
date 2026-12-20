# Student Lab & Environment Matrix (Days 1–3)

This guide shows **all lab environments**, **who owns each one**, **which tools to open on each day**, and **which pre-filled group config files** to use—without storing any passwords in Git. *(Your trainer distributes your personal initial passwords in class before Day 1 starts.)*

---

## 1. Student & Group Assignments (`user01` – `user20`)

Always open the [Azure Portal](https://portal.azure.com) in a **new Incognito / InPrivate browser window** (`Ctrl+Shift+N`) so your personal or company Microsoft account does not conflict.

| Student Account | Group | Role in Group Modules | Dedicated Windows VM (Bastion-Only) | Group RG | Group Env Files (`shared/env/`) |
|---|---|---|---|---|---|
| `user01@attt21.onmicrosoft.com` | **Group 1** | Member 1 (`M02` Active Lead) | `user01-vm` (`grp01-vms-rg`, `eastus2`) | `grp01-rg` | `learner-day01.grp01.ps1`, `learner-days-2-and-3.grp01.ps1` |
| `user02@attt21.onmicrosoft.com` | **Group 1** | Member 2 (`M03` Active Lead) | `user02-vm` (`grp01-vms-rg`, `eastus2`) | `grp01-rg` | `learner-day01.grp01.ps1`, `learner-days-2-and-3.grp01.ps1` |
| `user03@attt21.onmicrosoft.com` | **Group 1** | Member 3 (`M04` Active Lead) | `user03-vm` (`grp01-vms-rg`, `eastus2`) | `grp01-rg` | `learner-day01.grp01.ps1`, `learner-days-2-and-3.grp01.ps1` |
| `user04@attt21.onmicrosoft.com` | **Group 1** | Member 4 (`M05–M06` Active Lead) | `user04-vm` (`grp01-vms-rg`, `eastus2`) | `grp01-rg` | `learner-day01.grp01.ps1`, `learner-days-2-and-3.grp01.ps1` |
| `user05@attt21.onmicrosoft.com` | **Group 1** | Member 5 (`M07–M08` Active Lead) | `user05-vm` (`grp01-vms-rg`, `eastus2`) | `grp01-rg` | `learner-day01.grp01.ps1`, `learner-days-2-and-3.grp01.ps1` |
| `user06@attt21.onmicrosoft.com` | **Group 2** | Member 1 (`M02` Active Lead) | `user06-vm` (`grp02-vms-rg`, `eastus2`) | `grp02-rg` | `learner-day01.grp02.ps1`, `learner-days-2-and-3.grp02.ps1` |
| `user07@attt21.onmicrosoft.com` | **Group 2** | Member 2 (`M03` Active Lead) | `user07-vm` (`grp02-vms-rg`, `eastus2`) | `grp02-rg` | `learner-day01.grp02.ps1`, `learner-days-2-and-3.grp02.ps1` |
| `user08@attt21.onmicrosoft.com` | **Group 2** | Member 3 (`M04` Active Lead) | `user08-vm` (`grp02-vms-rg`, `eastus2`) | `grp02-rg` | `learner-day01.grp02.ps1`, `learner-days-2-and-3.grp02.ps1` |
| `user09@attt21.onmicrosoft.com` | **Group 2** | Member 4 (`M05–M06` Active Lead) | `user09-vm` (`grp02-vms-rg`, `eastus`) | `grp02-rg` | `learner-day01.grp02.ps1`, `learner-days-2-and-3.grp02.ps1` |
| `user10@attt21.onmicrosoft.com` | **Group 2** | Member 5 (`M07–M08` Active Lead) | `user10-vm` (`grp02-vms-rg`, `eastus`) | `grp02-rg` | `learner-day01.grp02.ps1`, `learner-days-2-and-3.grp02.ps1` |
| `user11@attt21.onmicrosoft.com` | **Group 3** | Member 1 (`M02` Active Lead) | `user11-vm` (`grp03-vms-rg`, `westus2`) | `grp03-rg` | `learner-day01.grp03.ps1`, `learner-days-2-and-3.grp03.ps1` |
| `user12@attt21.onmicrosoft.com` | **Group 3** | Member 2 (`M03` Active Lead) | `user12-vm` (`grp03-vms-rg`, `westus2`) | `grp03-rg` | `learner-day01.grp03.ps1`, `learner-days-2-and-3.grp03.ps1` |
| `user13@attt21.onmicrosoft.com` | **Group 3** | Member 3 (`M04` Active Lead) | `user13-vm` (`grp03-vms-rg`, `westus2`) | `grp03-rg` | `learner-day01.grp03.ps1`, `learner-days-2-and-3.grp03.ps1` |
| `user14@attt21.onmicrosoft.com` | **Group 3** | Member 4 (`M05–M06` Active Lead) | `user14-vm` (`grp03-vms-rg`, `westus2`) | `grp03-rg` | `learner-day01.grp03.ps1`, `learner-days-2-and-3.grp03.ps1` |
| `user15@attt21.onmicrosoft.com` | **Group 3** | Member 5 (`M07–M08` Active Lead) | `user15-vm` (`grp03-vms-rg`, `westus2`) | `grp03-rg` | `learner-day01.grp03.ps1`, `learner-days-2-and-3.grp03.ps1` |
| `user16@attt21.onmicrosoft.com` | **Group 4** | Member 1 (`M02` Active Lead) | `user16-vm` (`grp04-vms-rg`, `westus2`) | `grp04-rg` | `learner-day01.grp04.ps1`, `learner-days-2-and-3.grp04.ps1` |
| `user17@attt21.onmicrosoft.com` | **Group 4** | Member 2 (`M03` Active Lead) | `user17-vm` (`grp04-vms-rg`, `westus2`) | `grp04-rg` | `learner-day01.grp04.ps1`, `learner-days-2-and-3.grp04.ps1` |
| `user18@attt21.onmicrosoft.com` | **Group 4** | Member 3 (`M04` Active Lead) | `user18-vm` (`grp04-vms-rg`, `westus2`) | `grp04-rg` | `learner-day01.grp04.ps1`, `learner-days-2-and-3.grp04.ps1` |
| `user19@attt21.onmicrosoft.com` | **Group 4** | Member 4 (`M05–M06` Active Lead) | `user19-vm` (`grp04-vms-rg`, `westus2`) | `grp04-rg` | `learner-day01.grp04.ps1`, `learner-days-2-and-3.grp04.ps1` |
| `user20@attt21.onmicrosoft.com` | **Group 4** | Member 5 (`M07–M08` Active Lead) | `user20-vm` (`grp04-vms-rg`, `westus2`) | `grp04-rg` | `learner-day01.grp04.ps1`, `learner-days-2-and-3.grp04.ps1` |

> **What is an "Active Lead"?** Within a group of 5 teammates sharing one group environment (`grp01-rg`–`grp04-rg`), the **Active Lead** is the one person running shared write/deploy changes for that module so teammates never overwrite each other. Everyone else follows along, checks Portal IAM/logs, and runs read-only verification on their own VM or Cloud Shell.

---

## 2. Which Labs & Tools Are Used on Each Day

| Day & Modules | Where You Work | Primary Browser / Terminal Tools | Resources Used |
|---|---|---|---|
| **Day 1 (`M01`–`M04`)** | Azure Portal + Cloud Shell + Bastion / Guacamole | Azure Portal (`Incognito`), Azure Cloud Shell (PowerShell), Bastion to `userXX-vm` / `grp0X-iis` / `shared-probe` | `grp0X-rg`, `shared-vnet`, `training.internal`, `grp0X-iis`, `grp0X-nd26-app`, `grp0Xnd26st` |
| **Day 2 (`M05`–`M08`)** | Azure Portal + Cloud Shell + Guacamole + Jenkins | Azure Portal (`SQL`, `Blob`, `Key Vault`), Guacamole (`https://azurelinuxvm.centralindia.cloudapp.azure.com/guacamole/`), Jenkins (`https://azurelinuxvm.centralindia.cloudapp.azure.com/`), Mattermost (`https://azurelinuxvm.centralindia.cloudapp.azure.com/chat/`), Terraform | `grp0X-nd26-sql`, `grp0Xnd26st`, `grp0X-nd26-kv`, `grp0X-nd26-qa`, `shared-jenkins` |
| **Day 3 (`M09`–`M12`)** | Dedicated Windows VM + Cloud Shell + Azure Portal + Jenkins | `userXX-vm` (Bastion / Guacamole RDP for `smoke.py`, Playwright `ui.py`, `load.py`), Application Insights KQL, Jenkins | `grp0X-nd26-qa`, `grp0X-nd26-app`, `grp0X-ai`, `grp0X-nd26-sql`, `grp0Xnd26st`, `grp0X-nd26-kv` |

---

## 3. Group Resource Reference (Non-Secret)

| Resource | Group 1 | Group 2 | Group 3 | Group 4 |
|---|---|---|---|---|
| **Resource Group** | `grp01-rg` | `grp02-rg` | `grp03-rg` | `grp04-rg` |
| **Target IIS VM** | `grp01-iis` (`10.40.11.4`) | `grp02-iis` (`10.40.12.4`) | `grp03-iis` (`10.40.13.4`) | `grp04-iis` (`10.40.14.4`) |
| **App Service (`Day 1–2`)** | `grp01-nd26-app` | `grp02-nd26-app` | `grp03-nd26-app` | `grp04-nd26-app` |
| **Storage Account** | `grp01nd26st` | `grp02nd26st` | `grp03nd26st` | `grp04nd26st` |
| **Azure SQL Server / DB** | `grp01-nd26-sql` / `orderdeskdb` | `grp02-nd26-sql` / `orderdeskdb` | `grp03-nd26-sql` / `orderdeskdb` | `grp04-nd26-sql` / `orderdeskdb` |
| **Key Vault** | `grp01-nd26-kv` | `grp02-nd26-kv` | `grp03-nd26-kv` | `grp04-nd26-kv` |
| **App Insights** | `grp01-ai` | `grp02-ai` | `grp03-ai` | `grp04-ai` |
| **Terraform QA App & Region (`M07`)** | `grp01-nd26-qa` (`centralindia`) | `grp02-nd26-qa` (`eastus`) | `grp03-nd26-qa` (`southeastasia`) | `grp04-nd26-qa` (`uksouth`) |
| **Terraform Config (`day-02/terraform/`)** | `grp01.tfvars.example` | `grp02.tfvars.example` | `grp03.tfvars.example` | `grp04.tfvars.example` |

---

## 4. Day 1 Morning Readiness Check (Run Once Before `M01`)

1. Sign in to `https://portal.azure.com` (Incognito) with `userXX@attt21.onmicrosoft.com`.
2. Open the GitHub training repo and confirm `day-01/`, `day-02/`, `day-03/`, and `shared/` load cleanly.
3. Open **Azure Cloud Shell (PowerShell)** in the Azure Portal (`>_` icon) and confirm `az account show --query "{name:name, user:user.name}" -o table` works.
4. Open your dedicated VM (`userXX-vm`) via **Azure Portal → Bastion** *(use **`>>`** on the left edge to paste)* or open **Apache Guacamole** (`https://azurelinuxvm.centralindia.cloudapp.azure.com/guacamole/`) and confirm your personal terminal/desktop opens.
5. Open **Jenkins** (`https://azurelinuxvm.centralindia.cloudapp.azure.com/`) and **Mattermost Chat** (`https://azurelinuxvm.centralindia.cloudapp.azure.com/chat/`) and confirm login screens appear (HTTP `:80` URLs also remain active).
