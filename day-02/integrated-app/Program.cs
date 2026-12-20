using Azure.Identity;
using Microsoft.ApplicationInsights;
using Azure.Storage.Blobs;
using Microsoft.Data.SqlClient;
var builder = WebApplication.CreateBuilder(args);
if (!string.IsNullOrEmpty(builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"])) builder.Services.AddApplicationInsightsTelemetry();
var app = builder.Build();
var cfg = app.Configuration;
var release = File.ReadAllText(Path.Combine(app.Environment.ContentRootPath,"release.txt")).Trim();
app.MapGet("/health", () => Results.Ok(new {status="ok",release}));
app.MapGet("/", () => Results.Content($$"""
<!doctype html>
<html lang="en">
<head>
  <meta charset="utf-8" />
  <meta name="viewport" content="width=device-width,initial-scale=1" />
  <title>OrderDesk</title>
  <style>
    :root{--bg:#f4f7fb;--card:#fff;--ink:#0f172a;--muted:#475569;--blue:#0078d4;--border:#dbe4f0;--ok:#15803d;--warn:#b45309;--bad:#b91c1c}
    *{box-sizing:border-box} body{margin:0;font-family:"Segoe UI",system-ui,sans-serif;background:var(--bg);color:var(--ink)}
    header{background:linear-gradient(135deg,#0f172a 0%,#1e3a5f 100%);color:#fff;padding:18px 28px;display:flex;align-items:center;justify-content:space-between;gap:16px;flex-wrap:wrap}
    .brand{display:flex;align-items:center;gap:12px} h1{margin:0;font-size:24px;font-weight:700;letter-spacing:-.01em}
    .badge{background:var(--blue);color:#fff;padding:4px 12px;border-radius:999px;font-size:12px;font-weight:600}
    nav{display:flex;gap:10px;flex-wrap:wrap} nav a{color:#e2e8f0;text-decoration:none;font-size:14px;padding:7px 14px;border:1px solid rgba(255,255,255,.22);border-radius:8px;transition:.15s}
    nav a:hover{background:rgba(255,255,255,.12)}
    main{max-width:1020px;margin:24px auto;padding:0 16px;display:grid;gap:16px}
    .grid{display:grid;grid-template-columns:repeat(auto-fit,minmax(180px,1fr));gap:14px}
    .card{background:var(--card);border:1px solid var(--border);border-radius:12px;padding:16px;box-shadow:0 2px 6px rgba(15,23,42,.05)}
    .card h2{margin:0 0 8px;font-size:14px;color:var(--muted);text-transform:uppercase;letter-spacing:.04em}
    .stat{font-size:18px;font-weight:700} .ok{color:var(--ok)} .warn{color:var(--warn)} .bad{color:var(--bad)}
    .toolbar{display:flex;gap:10px;flex-wrap:wrap;align-items:center;justify-content:space-between;margin-bottom:12px}
    input,select,button{padding:7px 11px;border:1px solid var(--border);border-radius:6px;font-size:14px;background:#fff}
    button{background:var(--blue);color:#fff;border-color:var(--blue);cursor:pointer;font-weight:600} button:hover{opacity:.92}
    table{width:100%;border-collapse:collapse} th,td{text-align:left;padding:10px 12px;border-bottom:1px solid var(--border);font-size:14px}
    th{color:var(--muted);font-weight:600;background:#f8fafc}
    .pill{display:inline-block;padding:3px 9px;border-radius:999px;font-size:12px;font-weight:600}
    .pill.Ready{background:#dcfce7;color:var(--ok)} .pill.Pending{background:#fef3c7;color:var(--warn)}
  </style>
</head>
<body>
  <header>
    <div class="brand"><h1>OrderDesk</h1><span class="badge">Release: {{release}}</span></div>
    <nav>
      <a href="/api/orders">View orders</a>
      <a href="/health">Health JSON</a>
      <a href="/api/config">Config JSON</a>
      <a href="/api/document">Document JSON</a>
    </nav>
  </header>
  <main>
    <section class="grid">
      <div class="card"><h2>Service Health</h2><div id="healthStat" class="stat">Checking...</div></div>
      <div class="card"><h2>Key Vault Config</h2><div id="cfgStat" class="stat">Checking...</div></div>
      <div class="card"><h2>Blob Document</h2><div id="docStat" class="stat">Checking...</div></div>
      <div class="card"><h2>Total Orders</h2><div id="totalStat" class="stat">--</div></div>
      <div class="card"><h2>Ready / Pending</h2><div id="splitStat" class="stat">--</div></div>
    </section>
    <section class="card">
      <div class="toolbar">
        <strong>Live Orders</strong>
        <div style="display:flex;gap:8px;flex-wrap:wrap">
          <input id="q" type="search" placeholder="Filter by Order ID..." oninput="renderOrders()" />
          <select id="st" onchange="renderOrders()"><option value="">All statuses</option><option value="Ready">Ready</option><option value="Pending">Pending</option></select>
          <button type="button" onclick="loadAll()">Refresh</button>
        </div>
      </div>
      <table><thead><tr><th>Order ID</th><th>Status</th><th>Source</th></tr></thead><tbody id="rows"><tr><td colspan="3">Loading orders...</td></tr></tbody></table>
    </section>
  </main>
  <script>
    let allOrders=[];
    function renderOrders(){
      const q=document.getElementById('q').value.trim();
      const st=document.getElementById('st').value;
      const list=allOrders.filter(o=>(!q||String(o.id).includes(q))&&(!st||o.status===st));
      document.getElementById('rows').innerHTML=list.length?list.map(o=>`<tr><td>#${o.id}</td><td><span class="pill ${o.status}">${o.status}</span></td><td>Live API</td></tr>`).join(''):'<tr><td colspan="3">No matching orders</td></tr>';
    }
    async function loadAll(){
      try{const h=await fetch('/health');const j=await h.json();document.getElementById('healthStat').innerHTML=`<span class="ok">OK (${j.release})</span>`;}catch{document.getElementById('healthStat').innerHTML='<span class="bad">Unavailable</span>';}
      try{const c=await fetch('/api/config');const j=await c.json();document.getElementById('cfgStat').innerHTML=c.ok&&j.configured?'<span class="ok">Configured</span>':'<span class="bad">HTTP '+c.status+'</span>';}catch{document.getElementById('cfgStat').innerHTML='<span class="bad">Error</span>';}
      try{const d=await fetch('/api/document');const j=await d.json();document.getElementById('docStat').innerHTML=d.ok?`<span class="ok">${j.document}</span>`:'<span class="bad">HTTP '+d.status+'</span>';}catch{document.getElementById('docStat').innerHTML='<span class="bad">Error</span>';}
      try{const r=await fetch('/api/orders');if(!r.ok)throw 0;allOrders=await r.json();document.getElementById('totalStat').textContent=allOrders.length;document.getElementById('splitStat').innerHTML=`<span class="ok">${allOrders.filter(o=>o.status==='Ready').length}</span> / <span class="warn">${allOrders.filter(o=>o.status==='Pending').length}</span>`;renderOrders();}catch{document.getElementById('rows').innerHTML='<tr><td colspan="3" class="bad">Orders endpoint unavailable (HTTP 503)</td></tr>';}
    }
    loadAll();
  </script>
</body>
</html>
""","text/html"));
app.MapGet("/api/config", () => {
    var marker = cfg["TRAINING_MARKER"];
    var ready = !string.IsNullOrWhiteSpace(marker) && !marker.StartsWith("@Microsoft.KeyVault(");
    return ready ? Results.Ok(new {configured=true}) : Results.Json(new {configured=false},statusCode:503);
});
app.MapGet("/api/orders", async (ILogger<Program> logger, IServiceProvider services) => {
    try {
        if (cfg["LAB_DELAY"] == "true") await Task.Delay(1200);
        if (cfg["LAB_DEFECT"] == "true") throw new InvalidOperationException("Training defect enabled");
        if (cfg["DATA_MODE"] == "stub") return Results.Ok(new[]{new {id=101,status="Ready"},new {id=102,status="Pending"}});
        await using var cn = new SqlConnection(cfg["SQL_CONNECTION"]);
        await cn.OpenAsync();
        await using var cmd = new SqlCommand("SELECT Id, Status FROM dbo.Orders ORDER BY Id",cn);
        await using var rd = await cmd.ExecuteReaderAsync();
        var rows = new List<object>();
        while(await rd.ReadAsync()) rows.Add(new {id=rd.GetInt32(0),status=rd.GetString(1)});
        return Results.Ok(rows);
    } catch(Exception ex) { logger.LogError("Order lookup failed: {Type}",ex.GetType().Name); services.GetService<TelemetryClient>()?.TrackException(ex); return Results.StatusCode(503); }
});
app.MapGet("/api/document", async (ILogger<Program> logger, IServiceProvider services) => {
    try {
        var blob = new BlobClient(new Uri(cfg["BLOB_URL"]!),new ManagedIdentityCredential());
        var response = await blob.DownloadContentAsync();
        return Results.Ok(new {document=response.Value.Content.ToString()});
    } catch(Exception ex) {logger.LogError("Document lookup failed: {Type}",ex.GetType().Name); services.GetService<TelemetryClient>()?.TrackException(ex);return Results.StatusCode(503);}
});
app.Run();
