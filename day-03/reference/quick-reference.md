# Day 3 quick reference
`python ../shared/testing/smoke.py $QaUrl` — release/data/config checks.
`python ../shared/testing/ui.py $QaUrl` — browser navigation and order data.
`python ../shared/testing/load.py $QaUrl` — 20 bounded requests, own QA URL only.
`./scripts/Invoke-QAExperiment.ps1 -Scenario Error|Delay|Dependency` — use one scenario argument, not the literal pipe expression.
KQL: `where` filters, `project` selects columns, `summarize` aggregates, `order by` sorts. Use operation ID to correlate request and exception. Application Insights aliases differ from workspace names. See supplied KQL files.
Release GO only after correct version, passing regression and safety checks; otherwise HOLD.
