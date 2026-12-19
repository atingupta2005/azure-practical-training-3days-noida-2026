# M10 — Synthetic telemetry fallback (trainer-directed only)

Use only if live ingestion is delayed. These invented records represent OrderDesk behavior; they are not captured Azure telemetry and cannot satisfy live monitoring validation. Run each complete query in an available Azure Logs editor, or read the rows offline if the editor is unavailable. No new resource or data ingestion is required. Do not upload real customer telemetry.

## 1. Identify the failed request and compare latency

```kusto
let SampleRequests = datatable(Name:string, ResultCode:string, Success:bool, DurationMs:real, OperationId:string, Phase:string)
[
 "GET /health", "200", true, 35.0, "synthetic-01", "baseline",
 "GET /api/orders", "200", true, 180.0, "synthetic-02", "baseline",
 "GET /api/orders", "200", true, 220.0, "synthetic-03", "baseline",
 "GET /api/orders", "503", false, 75.0, "synthetic-04", "error",
 "GET /health", "200", true, 40.0, "synthetic-05", "error",
 "GET /api/orders", "200", true, 1380.0, "synthetic-06", "delay",
 "GET /api/orders", "200", true, 1420.0, "synthetic-07", "delay",
 "GET /api/orders", "200", true, 195.0, "synthetic-08", "recovery"
];
SampleRequests | where Name == "GET /api/orders" | summarize Rows=count(), Failures=countif(Success == false), MeanMs=avg(DurationMs) by Phase
```

Expected: baseline mean 200 ms; delay mean 1400 ms; error one failure; recovery 195 ms. These are synthetic teaching values, not SLA measurements.

## 2. Correlate an exception with the failed request

```kusto
let SampleRequests = datatable(Name:string, ResultCode:string, OperationId:string)
["GET /api/orders", "503", "synthetic-04", "GET /health", "200", "synthetic-05"];
let SampleExceptions = datatable(OperationId:string, ExceptionType:string, Message:string)
["synthetic-04", "InvalidOperationException", "Training defect enabled"];
SampleRequests | where ResultCode == "503" | join kind=inner SampleExceptions on OperationId | project Name, ResultCode, OperationId, ExceptionType, Message
```

Expected: synthetic-04 links the orders request with the injected defect. Discuss why process health alone is insufficient. Record FALLBACK in the evidence sheet; repeat live telemetry checks before approving classroom readiness.

Reference: https://learn.microsoft.com/en-us/azure/azure-monitor/app/data-model-request-telemetry
