# Mattermost Users and Groups

---

## 1. Administrator Account

| Username | Email | Role | Verification |
| --- | --- | --- | --- |
| `atingupta2005` | `atingupta2005@gmail.com` | System Administrator (`system_admin`) | Verified HTTPS login (`PASS`), added to all 5 core channels & `group-01`–`group-04` |

---

## 2. Participant Accounts (`user01`–`user20`)

All 20 accounts (`user01` through `user20`) exist in team `ATT` with standard participant (`system_user`) privileges and **no** system administrator privileges.

| Lab Group | Accounts | Private Channel | Paired Azure Group RG |
| --- | --- | --- | --- |
| **Group 01** | `user01`–`user05` | `group-01` (`Group 01 (user01-user05)`) | `grp01-rg` / `grp01-vms-rg` |
| **Group 02** | `user06`–`user10` | `group-02` (`Group 02 (user06-user10)`) | `grp02-rg` / `grp02-vms-rg` |
| **Group 03** | `user11`–`user15` | `group-03` (`Group 03 (user11-user15)`) | `grp03-rg` / `grp03-vms-rg` |
| **Group 04** | `user16`–`user20` | `group-04` (`Group 04 (user16-user20)`) | `grp04-rg` / `grp04-vms-rg` |

Each `group-0X` private channel includes its 5 assigned participants plus `atingupta2005` (6 total members per private channel) so teams can coordinate Active Lead turns and share group-specific outputs without cluttering public channels.
