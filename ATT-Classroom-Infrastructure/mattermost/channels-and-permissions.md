# Mattermost Channels and Permissions

**Team:** `ATT` (`https://azurelinuxvm.centralindia.cloudapp.azure.com/chat/`)

---

## 1. Classroom Channels

| Channel | Type | Members | Intended Purpose | Verified Functional Status |
| --- | --- | --- | --- | --- |
| `announcements` | Open (`O`) | `21` (`user01`–`user20` + `atingupta2005`) | Trainer schedules, notices, and important updates | **WARNING:** Unlicensed Mattermost edition (`licenses = 0`) allows `user01` API post (`ALLOWED_UNLICENSED_EDITION`); header policy rule directs participants to post only in `#doubts-questions` |
| `classroom-discussion` | Open (`O`) | `21` | Open class discussion and peer sharing | **PASS:** All participants can read/post |
| `doubts-questions` | Open (`O`) | `21` | Technical Q&A, errors, and troubleshooting | **PASS:** Tested `user01` post creation over HTTPS (`PASS`) and cleanup |
| `learning-resources` | Open (`O`) | `21` | PDFs, slides, links, and reference material | **PASS:** Tested admin PDF upload (`multipart/form-data`) + `user01` download (`200 OK`, `%PDF-1.4`) |
| `polls` | Open (`O`) | `21` | Knowledge checks & class polls via `/poll` | **PASS:** Tested `/poll` creation + `user01` interactive vote via `/posts/{id}/actions/{action_id}` (`HTTP_200`, `HAS_TOTAL_VOTES=True`) |

---

## 2. Group Private Channels (`group-01`–`group-04`)

| Channel | Type | Members | Scope |
| --- | --- | --- | --- |
| `group-01` | Private (`P`) | `6` (`user01`–`user05` + `atingupta2005`) | Group 1 private lab coordination |
| `group-02` | Private (`P`) | `6` (`user06`–`user10` + `atingupta2005`) | Group 2 private lab coordination |
| `group-03` | Private (`P`) | `6` (`user11`–`user15` + `atingupta2005`) | Group 3 private lab coordination |
| `group-04` | Private (`P`) | `6` (`user16`–`user20` + `atingupta2005`) | Group 4 private lab coordination |

> **Why Private Channels instead of separate Teams:** Separate Mattermost teams fragment classroom search and announcements. Private channels inside team `ATT` keep all participants together while letting each 5-person group coordinate Active Lead handoffs privately.

---

## 3. Direct & Group Messaging Verification

| Test Case | Actors | Result |
| --- | --- | --- |
| 1:1 Direct Message | `user01` -> `user02` over HTTPS | **PASS** (post created and cleaned up) |
| Group Direct Message | `user01` + `user02` + `atingupta2005` over HTTPS | **PASS** (post created and cleaned up) |

---

## 4. Permission Hardening & Edition Limitation

- Verified all 20 participant accounts (`user01`–`user20`) have standard `system_user` role with zero `system_admin` privileges.
- Verified Mattermost `licenses` table row count is `0` and calling `POST /api/v4/schemes` (`scope: channel`) returns `HTTP 501` (`api.scheme.create_scheme.license.error`: `"Your license does not support creating permissions schemes."`). Programmatic per-channel read-only enforcement on `announcements` is blocked by licensing (removing global `create_post` from `channel_user` would break `#classroom-discussion`, `#doubts-questions`, and `group-01`–`group-04`).
- **Safest available workaround applied:** Added `atingupta2005` to `#announcements` and set the channel header to: `"Trainer announcements, schedules & lab updates. (Participants: please post questions in #doubts-questions.)"` No participant account passwords or roles were altered.
