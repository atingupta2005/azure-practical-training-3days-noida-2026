# Day 3 KQL Queries

Application Insights & Log Analytics Kusto queries for `M10` & `M12`.

| File | How It Works Behind the Scenes |
|---|---|
| `queries.kql` | Application Insights queries (`requests`, `exceptions`) used in **Monitoring → Logs** to sort recent traffic, filter failed `503` calls, measure `avg(duration)` & `percentile(duration,95)`, and correlate failures by `operation_Id`. |
| `workspace-queries.kql` | Equivalent Log Analytics Workspace KQL queries (`AppRequests`, `AppExceptions`) using `_ResourceId` / `OperationId` when querying the central workspace (`grp0X-law`) directly. |
