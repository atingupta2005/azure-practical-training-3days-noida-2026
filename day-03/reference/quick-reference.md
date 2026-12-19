# Day 3 quick reference
`python ./05_Source_Code/Testing/smoke.py $QaUrl` — release/data/config checks.
`python ./05_Source_Code/Testing/ui.py $QaUrl` — browser navigation and order data.
`python ./05_Source_Code/Testing/load.py $QaUrl` — 20 bounded requests, own QA URL only.
`./day-03/Invoke-QAExperiment.ps1 -Scenario Error|Delay|Dependency` — use one scenario argument, not the literal pipe expression.
KQL: `where` filters, `project` selects columns, `summarize` aggregates, `order by` sorts. Use operation ID to correlate request and exception. Application Insights aliases differ from workspace names. See supplied KQL files.
Release GO only after correct version, passing regression and safety checks; otherwise HOLD.
