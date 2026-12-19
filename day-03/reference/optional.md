# Day 3 Optional Practice

Complete these read-only exercises only after finishing all mandatory Day 3 modules (`M09`–`M12`).

## O09: Calculate Error Percentage Manually
- Compare two captured `load.py` runs (baseline vs `Error` window) and compute `error_pct = (errors / requests) * 100`.
- Verify why `observed_rps` drops when `LAB_DELAY=true` adds `1200ms` per request.

## O10: Group Requests by Result Code (KQL)
Run this read-only query in **Application Insights → Logs**:
```kusto
requests
| where timestamp > ago(2h)
| summarize Requests=count() by resultCode, success
| order by Requests desc
```

## O11: Security Audit Checklist Verification
- Verify in Azure Portal that `grp0X-nd26-qa` has **HTTPS Only = On**, `grp0Xnd26st` has **Private** container access, and `grp0X-nd26-kv` uses **Azure RBAC**.

## O12: Evidence Peer Review
- Review another group's sanitized `day-03/reference/evidence.md` checklist (without accessing their Azure resources) and confirm every **GO / HOLD** criterion has matching proof.
