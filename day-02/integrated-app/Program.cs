using Azure.Identity;
using Microsoft.ApplicationInsights;
using Azure.Storage.Blobs;
using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);
if (!string.IsNullOrEmpty(builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"]))
    builder.Services.AddApplicationInsightsTelemetry();

var app = builder.Build();
var cfg = app.Configuration;
var release = File.ReadAllText(Path.Combine(app.Environment.ContentRootPath, "release.txt")).Trim();
// Set ENABLE_QA_TOOLS=false in Production so end users see only Live Orders (no SLA or QA diagnostic tabs).
var showQaTools = !string.Equals(cfg["ENABLE_QA_TOOLS"], "false", StringComparison.OrdinalIgnoreCase);

app.MapGet("/health", () => Results.Ok(new { status = "ok", release }));

app.MapGet("/", () => {
    var qaTabsHtml = showQaTools ? """
    <div class="tabs">
      <button type="button" class="tab active" onclick="showTab('orders',this)">1. Live SQL Orders</button>
      <button type="button" class="tab" onclick="showTab('deps',this)">2. Dependency SLA Inspector</button>
      <button type="button" class="tab" onclick="showTab('probe',this)">3. QA Endpoint &amp; Negative Runner</button>
    </div>
    """ : "";
    var qaPanelsHtml = showQaTools ? """
    <section id="tab-deps" class="card hidden">
      <div class="toolbar"><strong>Dependency Status &amp; Response Time (ms)</strong><button type="button" onclick="loadAll()">Re-measure SLA</button></div>
      <table><thead><tr><th>Endpoint</th><th>Azure Dependency</th><th>HTTP Status</th><th>Latency</th></tr></thead><tbody id="depRows"></tbody></table>
    </section>
    <section id="tab-probe" class="card hidden">
      <div class="toolbar"><strong>QA Contract &amp; Negative Check Console</strong></div>
      <div style="display:flex;gap:8px;flex-wrap:wrap;margin-bottom:12px">
        <button type="button" onclick="probe('/health')">GET /health</button>
        <button type="button" onclick="probe('/api/orders')">GET /api/orders</button>
        <button type="button" onclick="probe('/api/config')">GET /api/config</button>
        <button type="button" onclick="probe('/api/document')">GET /api/document</button>
        <button type="button" onclick="probe('/api/orders/999')">Negative: GET /api/orders/999 (404)</button>
      </div>
      <pre id="probeOut" class="codebox">Run any endpoint check to inspect status code, latency, and JSON contract...</pre>
    </section>
    """ : "";
    return Results.Content($$"""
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
    main{max-width:1040px;margin:24px auto;padding:0 16px;display:grid;gap:16px}
    .tabs{display:flex;gap:8px;flex-wrap:wrap}
    .tab{background:#fff;color:var(--ink);border:1px solid var(--border);padding:8px 14px;border-radius:8px;cursor:pointer;font-weight:600}
    .tab.active{background:var(--blue);color:#fff;border-color:var(--blue)}
    .hidden{display:none}
    .grid{display:grid;grid-template-columns:repeat(auto-fit,minmax(180px,1fr));gap:14px}
    .card{background:var(--card);border:1px solid var(--border);border-radius:12px;padding:16px;box-shadow:0 2px 6px rgba(15,23,42,.05)}
    .card h2{margin:0 0 8px;font-size:13px;color:var(--muted);text-transform:uppercase;letter-spacing:.04em}
    .stat{font-size:18px;font-weight:700} .ok{color:var(--ok)} .warn{color:var(--warn)} .bad{color:var(--bad)}
    .toolbar{display:flex;gap:10px;flex-wrap:wrap;align-items:center;justify-content:space-between;margin-bottom:12px}
    input,select,button{padding:7px 11px;border:1px solid var(--border);border-radius:6px;font-size:14px;background:#fff}
    button{background:var(--blue);color:#fff;border-color:var(--blue);cursor:pointer;font-weight:600} button:hover{opacity:.92}
    .btn-sec{background:#fff;color:var(--ink);border-color:var(--border)}
    .codebox{background:#0f172a;color:#e2e8f0;padding:14px;border-radius:8px;overflow:auto;font-size:13px;margin:0}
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
    {{qaTabsHtml}}
    <section class="grid">
      <div class="card"><h2>Service Health</h2><div id="healthStat" class="stat">Checking...</div></div>
      <div class="card"><h2>Key Vault Config</h2><div id="cfgStat" class="stat">Checking...</div></div>
      <div class="card"><h2>Blob Document</h2><div id="docStat" class="stat">Checking...</div></div>
      <div class="card"><h2>Total Orders</h2><div id="totalStat" class="stat">--</div></div>
      <div class="card"><h2>Ready / Pending</h2><div id="splitStat" class="stat">--</div></div>
    </section>
    <section id="tab-orders" class="card">
      <div class="toolbar">
        <strong>Live Orders</strong>
        <div style="display:flex;gap:8px;flex-wrap:wrap">
          <input id="q" type="search" placeholder="Filter by Order ID..." oninput="renderOrders()" />
          <select id="st" onchange="renderOrders()"><option value="">All statuses</option><option value="Ready">Ready</option><option value="Pending">Pending</option></select>
          <button type="button" onclick="loadAll()">Refresh</button>
          <button type="button" class="btn-sec" onclick="exportCsv()">Export CSV</button>
        </div>
      </div>
      <table><thead><tr><th>Order ID</th><th>Status</th><th>Source</th></tr></thead><tbody id="rows"><tr><td colspan="3">Loading orders...</td></tr></tbody></table>
    </section>
    {{qaPanelsHtml}}
  </main>
  <script>
    let allOrders=[];
    function showTab(id, btn){
      ['orders','deps','probe'].forEach(k=>document.getElementById('tab-'+k)?.classList.toggle('hidden', k!==id));
      document.querySelectorAll('.tab').forEach(b=>b.classList.remove('active'));
      if(btn) btn.classList.add('active');
    }
    function renderOrders(){
      const q=document.getElementById('q').value.trim();
      const st=document.getElementById('st').value;
      const list=allOrders.filter(o=>(!q||String(o.id).includes(q))&&(!st||o.status===st));
      document.getElementById('rows').innerHTML=list.length?list.map(o=>`<tr><td><strong>#${o.id}</strong></td><td><span class="pill ${o.status}">${o.status}</span></td><td>Azure SQL / Live API</td></tr>`).join(''):'<tr><td colspan="3">No matching orders</td></tr>';
    }
    async function timed(url){ const t0=performance.now(); const r=await fetch(url); return {r, ms:Math.round(performance.now()-t0)}; }
    async function loadAll(){
      const depLog=[];
      try{const {r,ms}=await timed('/health');const j=await r.json();document.getElementById('healthStat').innerHTML=`<span class="ok">OK (${j.release})</span>`;depLog.push(['/health','App Process',r.status,ms+' ms']);}catch{document.getElementById('healthStat').innerHTML='<span class="bad">Unavailable</span>';}
      try{const {r,ms}=await timed('/api/config');const j=await r.json();document.getElementById('cfgStat').innerHTML=r.ok&&j.configured?'<span class="ok">Configured</span>':'<span class="bad">HTTP '+r.status+'</span>';depLog.push(['/api/config','Key Vault Reference',r.status,ms+' ms']);}catch{document.getElementById('cfgStat').innerHTML='<span class="bad">Error</span>';}
      try{const {r,ms}=await timed('/api/document');const j=await r.json();document.getElementById('docStat').innerHTML=r.ok?`<span class="ok">${j.document}</span>`:'<span class="bad">HTTP '+r.status+'</span>';depLog.push(['/api/document','Blob Managed Identity',r.status,ms+' ms']);}catch{document.getElementById('docStat').innerHTML='<span class="bad">Error</span>';}
      try{const {r,ms}=await timed('/api/orders');depLog.push(['/api/orders','Azure SQL Managed Identity',r.status,ms+' ms']);if(!r.ok)throw 0;allOrders=await r.json();document.getElementById('totalStat').textContent=allOrders.length;document.getElementById('splitStat').innerHTML=`<span class="ok">${allOrders.filter(o=>o.status==='Ready').length}</span> / <span class="warn">${allOrders.filter(o=>o.status==='Pending').length}</span>`;renderOrders();}catch{document.getElementById('rows').innerHTML='<tr><td colspan="3" class="bad">Orders endpoint unavailable (HTTP 503)</td></tr>';}
      const depEl = document.getElementById('depRows');
      if (depEl) depEl.innerHTML=depLog.map(x=>`<tr><td><code>${x[0]}</code></td><td>${x[1]}</td><td>${x[2]}</td><td>${x[3]}</td></tr>`).join('');
    }
    function exportCsv(){
      const csv='id,status\n'+allOrders.map(o=>`${o.id},${o.status}`).join('\n');
      const a=document.createElement('a'); a.href=URL.createObjectURL(new Blob([csv],{type:'text/csv'})); a.download='orders-v3.csv'; a.click();
    }
    async function probe(p){
      const {r,ms}=await timed(p); const t=await r.text();
      document.getElementById('probeOut').textContent=`HTTP ${r.status} (${ms} ms) — ${p}\n\n${t}`;
    }
    loadAll();
  </script>
</body>
</html>
""","text/html");
});

app.MapGet("/api/config", () => {
    var marker = cfg["TRAINING_MARKER"];
    var ready = !string.IsNullOrWhiteSpace(marker) && !marker.StartsWith("@Microsoft.KeyVault(");
    return ready ? Results.Ok(new { configured = true }) : Results.Json(new { configured = false }, statusCode: 503);
});

app.MapGet("/api/orders", async (ILogger<Program> logger, IServiceProvider services) => {
    try {
        if (cfg["LAB_DELAY"] == "true") await Task.Delay(1200);
        if (cfg["LAB_DEFECT"] == "true") throw new InvalidOperationException("Training defect enabled");
        if (cfg["DATA_MODE"] == "stub") return Results.Ok(new[] { new { id = 101, status = "Ready" }, new { id = 102, status = "Pending" } });
        await using var cn = new SqlConnection(cfg["SQL_CONNECTION"]);
        await cn.OpenAsync();
        await using var cmd = new SqlCommand("SELECT Id, Status FROM dbo.Orders ORDER BY Id", cn);
        await using var rd = await cmd.ExecuteReaderAsync();
        var rows = new List<object>();
        while (await rd.ReadAsync()) rows.Add(new { id = rd.GetInt32(0), status = rd.GetString(1) });
        return Results.Ok(rows);
    } catch (Exception ex) {
        logger.LogError("Order lookup failed: {Type}", ex.GetType().Name);
        services.GetService<TelemetryClient>()?.TrackException(ex);
        return Results.StatusCode(503);
    }
});

app.MapGet("/api/orders/{id:int}", async (int id, ILogger<Program> logger, IServiceProvider services) => {
    try {
        if (cfg["LAB_DELAY"] == "true") await Task.Delay(1200);
        if (cfg["LAB_DEFECT"] == "true") throw new InvalidOperationException("Training defect enabled");
        if (cfg["DATA_MODE"] == "stub") {
            if (id == 101) return Results.Ok(new { id = 101, status = "Ready" });
            if (id == 102) return Results.Ok(new { id = 102, status = "Pending" });
            return Results.NotFound(new { error = $"Order {id} not found" });
        }
        await using var cn = new SqlConnection(cfg["SQL_CONNECTION"]);
        await cn.OpenAsync();
        await using var cmd = new SqlCommand("SELECT Id, Status FROM dbo.Orders WHERE Id=@id", cn);
        cmd.Parameters.AddWithValue("@id", id);
        await using var rd = await cmd.ExecuteReaderAsync();
        if (await rd.ReadAsync()) return Results.Ok(new { id = rd.GetInt32(0), status = rd.GetString(1) });
        return Results.NotFound(new { error = $"Order {id} not found" });
    } catch (Exception ex) {
        logger.LogError("Order single lookup failed: {Type}", ex.GetType().Name);
        services.GetService<TelemetryClient>()?.TrackException(ex);
        return Results.StatusCode(503);
    }
});

app.MapGet("/api/document", async (ILogger<Program> logger, IServiceProvider services) => {
    try {
        var blob = new BlobClient(new Uri(cfg["BLOB_URL"]!), new ManagedIdentityCredential());
        var response = await blob.DownloadContentAsync();
        return Results.Ok(new { document = response.Value.Content.ToString() });
    } catch (Exception ex) {
        logger.LogError("Document lookup failed: {Type}", ex.GetType().Name);
        services.GetService<TelemetryClient>()?.TrackException(ex);
        return Results.StatusCode(503);
    }
});

app.Run();
