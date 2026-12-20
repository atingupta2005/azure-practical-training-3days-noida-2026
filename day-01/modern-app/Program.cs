var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var cfg = app.Configuration;
var release = File.ReadAllText(Path.Combine(app.Environment.ContentRootPath, "release.txt")).Trim('\uFEFF', '\r', '\n', ' ');
var isV2 = string.Equals(release, "v2", StringComparison.OrdinalIgnoreCase);
// Set ENABLE_QA_TOOLS=false in Production so end users see only the storefront (no QA diagnostic tabs).
var showQaTools = isV2 && !string.Equals(cfg["ENABLE_QA_TOOLS"], "false", StringComparison.OrdinalIgnoreCase);

static object[] BaselineOrders() => new[]
{
    new { id = 101, status = "Ready" },
    new { id = 102, status = "Pending" }
};

app.MapGet("/health", () => Results.Ok(new { status = "ok", release }));
app.MapGet("/api/orders", () => Results.Ok(BaselineOrders()));
app.MapGet("/api/orders/{id:int}", (int id) =>
{
    var match = BaselineOrders().FirstOrDefault(o => (int)o.GetType().GetProperty("id")!.GetValue(o)! == id);
    return match is not null ? Results.Ok(match) : Results.NotFound(new { error = $"Order {id} not found" });
});

app.MapGet("/", () =>
{
    var safeRelease = System.Net.WebUtility.HtmlEncode(release);
    var v2TabsHtml = showQaTools ? """
    <div class="v2-banner">V2 Release Active — QA Tools Enabled (ENABLE_QA_TOOLS=false hides QA tabs in Production)</div>
    <div class="tabs" role="tablist">
      <button type="button" class="tab active" onclick="showTab('queue',this)">1. Orders Queue</button>
      <button type="button" class="tab" onclick="showTab('form',this)">2. Create Test Order (QA)</button>
      <button type="button" class="tab" onclick="showTab('api',this)">3. API Contract Checker</button>
    </div>
    """ : "";

    var v2PanelsHtml = showQaTools ? """
    <section id="panel-form" class="card hidden">
      <div class="toolbar"><strong>QA Order Validation Sandbox</strong><span class="hint">Validates inputs before submission without altering /api/orders contract</span></div>
      <form onsubmit="return addQaOrder(event)" class="qa-form">
        <label>Order ID (&gt; 100)<input id="qaId" type="number" min="101" max="9999" value="103" required /></label>
        <label>Customer Ref<input id="qaCust" type="text" placeholder="QA-Smoke-Customer" value="Contoso-QA" required /></label>
        <label>Status
          <select id="qaStatus"><option value="Ready">Ready</option><option value="Pending">Pending</option></select>
        </label>
        <button type="submit">Validate &amp; Add Row</button>
      </form>
      <div id="qaMsg" class="hint" style="margin:10px 0"></div>
      <table><thead><tr><th>Order ID</th><th>Customer Ref</th><th>Status</th><th>Validation</th></tr></thead><tbody id="qaRows"></tbody></table>
    </section>
    <section id="panel-api" class="card hidden">
      <div class="toolbar"><strong>One-Click QA Endpoint Checks</strong><span class="hint">Verify positive 200 &amp; negative 404 contracts directly</span></div>
      <div style="display:flex;gap:8px;flex-wrap:wrap;margin-bottom:12px">
        <button type="button" onclick="probe('/health')">GET /health</button>
        <button type="button" onclick="probe('/api/orders')">GET /api/orders</button>
        <button type="button" onclick="probe('/api/orders/101')">GET /api/orders/101</button>
        <button type="button" class="btn-warn" onclick="probe('/api/orders/999')">Negative: GET /api/orders/999 (404)</button>
      </div>
      <pre id="apiOut" class="codebox">Click any endpoint button above to inspect HTTP status, latency, and JSON payload...</pre>
    </section>
    """ : "";

    var html = $$"""
<!doctype html>
<html lang="en">
<head>
  <meta charset="utf-8" />
  <meta name="viewport" content="width=device-width,initial-scale=1" />
  <title>OrderDesk</title>
  <style>
    :root{--bg:#f1f5f9;--card:#ffffff;--ink:#0f172a;--muted:#475569;--blue:#0078d4;--border:#dbe4f0;--ok:#15803d;--warn:#b45309;--bad:#b91c1c}
    *{box-sizing:border-box}
    body{margin:0;font-family:"Segoe UI",system-ui,sans-serif;background:var(--bg);color:var(--ink)}
    header{background:linear-gradient(135deg,#0f172a 0%,#1e3a5f 100%);color:#fff;padding:18px 28px;display:flex;align-items:center;justify-content:space-between;gap:16px;flex-wrap:wrap}
    .brand{display:flex;align-items:center;gap:12px}
    h1{margin:0;font-size:24px;font-weight:700;letter-spacing:-.01em}
    .badge{background:var(--blue);color:#fff;padding:4px 12px;border-radius:999px;font-size:12px;font-weight:600}
    nav{display:flex;gap:10px;flex-wrap:wrap}
    nav a{color:#e2e8f0;text-decoration:none;font-size:14px;padding:7px 14px;border:1px solid rgba(255,255,255,.22);border-radius:8px;transition:.15s}
    nav a:hover{background:rgba(255,255,255,.12)}
    main{max-width:980px;margin:24px auto;padding:0 16px;display:grid;gap:16px}
    .v2-banner{background:#dcfce7;color:#14532d;border:1px solid #86efac;border-radius:10px;padding:10px 14px;font-size:14px;font-weight:600}
    .tabs{display:flex;gap:8px;flex-wrap:wrap}
    .tab{background:#fff;color:var(--ink);border:1px solid var(--border);padding:8px 14px;border-radius:8px;cursor:pointer;font-weight:600}
    .tab.active{background:var(--blue);color:#fff;border-color:var(--blue)}
    .hidden{display:none}
    .kpis{display:grid;grid-template-columns:repeat(auto-fit,minmax(200px,1fr));gap:14px}
    .card{background:var(--card);border:1px solid var(--border);border-radius:12px;padding:18px;box-shadow:0 2px 6px rgba(15,23,42,.05)}
    .card h2{margin:0 0 6px;font-size:12px;color:var(--muted);text-transform:uppercase;letter-spacing:.06em}
    .num{font-size:26px;font-weight:700}
    .ok{color:var(--ok)} .warn{color:var(--warn)} .bad{color:var(--bad)}
    .toolbar{display:flex;gap:10px;flex-wrap:wrap;align-items:center;justify-content:space-between;margin-bottom:14px}
    .hint{color:var(--muted);font-size:13px}
    input,select,button{padding:8px 12px;border:1px solid var(--border);border-radius:8px;font-size:14px;background:#fff}
    button{background:var(--blue);color:#fff;border-color:var(--blue);cursor:pointer;font-weight:600}
    .btn-sec{background:#fff;color:var(--ink);border-color:var(--border)}
    .btn-warn{background:#b45309;border-color:#b45309}
    .qa-form{display:grid;grid-template-columns:repeat(auto-fit,minmax(170px,1fr));gap:12px;align-items:end}
    .qa-form label{display:grid;gap:4px;font-size:13px;font-weight:600;color:var(--muted)}
    .codebox{background:#0f172a;color:#e2e8f0;padding:14px;border-radius:8px;overflow:auto;font-size:13px;margin:0}
    table{width:100%;border-collapse:collapse}
    th,td{text-align:left;padding:11px 14px;border-bottom:1px solid var(--border);font-size:14px}
    th{color:var(--muted);font-weight:600;background:#f8fafc}
    .pill{display:inline-block;padding:3px 10px;border-radius:999px;font-size:12px;font-weight:600}
    .pill.Ready{background:#dcfce7;color:var(--ok)}
    .pill.Pending{background:#fef3c7;color:var(--warn)}
    footer{text-align:center;color:var(--muted);font-size:12px;padding:8px 0 20px}
  </style>
</head>
<body>
  <header>
    <div class="brand">
      <h1>OrderDesk</h1>
      <span class="badge">Release: {{safeRelease}}</span>
    </div>
    <nav>
      <a href="/api/orders">View orders</a>
      <a href="/health">Health JSON</a>
      {{(showQaTools ? "<a href='/api/orders/101'>Order #101 JSON</a>" : "")}}
    </nav>
  </header>
  <main>
    {{v2TabsHtml}}
    <section class="kpis">
      <div class="card"><h2>Total Orders</h2><div id="kTotal" class="num">--</div></div>
      <div class="card"><h2>Ready to Ship</h2><div id="kReady" class="num ok">--</div></div>
      <div class="card"><h2>Pending Review</h2><div id="kPending" class="num warn">--</div></div>
    </section>
    <section id="panel-queue" class="card">
      <div class="toolbar">
        <strong>Order Queue ({{safeRelease}})</strong>
        <div style="display:flex;gap:8px;flex-wrap:wrap">
          <input id="q" type="search" placeholder="Search Order ID..." oninput="renderOrders()" />
          <select id="st" onchange="renderOrders()">
            <option value="">All statuses</option>
            <option value="Ready">Ready</option>
            <option value="Pending">Pending</option>
          </select>
          <button type="button" onclick="loadOrders()">Refresh</button>
          {{(isV2 ? "<button type='button' class='btn-sec' onclick='exportCsv()'>Export CSV</button>" : "")}}
        </div>
      </div>
      <table>
        <thead><tr><th>Order ID</th><th>Status</th><th>Environment</th></tr></thead>
        <tbody id="rows"><tr><td colspan="3">Loading orders...</td></tr></tbody>
      </table>
    </section>
    {{v2PanelsHtml}}
  </main>
  <footer>OrderDesk &middot; Azure App Service (.NET 10) &middot; Release {{safeRelease}}</footer>
  <script>
    let orders = [];
    let qaOrders = [];
    function showTab(id, btn) {
      ['queue','form','api'].forEach(k => {
        const el = document.getElementById('panel-' + k);
        if (el) el.classList.toggle('hidden', k !== id);
      });
      document.querySelectorAll('.tab').forEach(b => b.classList.remove('active'));
      if (btn) btn.classList.add('active');
    }
    function renderOrders() {
      const q = document.getElementById('q').value.trim();
      const st = document.getElementById('st').value;
      const list = orders.filter(o => (!q || String(o.id).includes(q)) && (!st || o.status === st));
      document.getElementById('rows').innerHTML = list.length
        ? list.map(o => `<tr><td><strong>#${o.id}</strong></td><td><span class="pill ${o.status}">${o.status}</span></td><td>App Service ({{safeRelease}})</td></tr>`).join('')
        : '<tr><td colspan="3">No matching orders</td></tr>';
    }
    async function loadOrders() {
      const r = await fetch('/api/orders');
      orders = await r.json();
      document.getElementById('kTotal').textContent = orders.length;
      document.getElementById('kReady').textContent = orders.filter(o => o.status === 'Ready').length;
      document.getElementById('kPending').textContent = orders.filter(o => o.status === 'Pending').length;
      renderOrders();
    }
    function exportCsv() {
      const csv = 'id,status\\n' + orders.map(o => `${o.id},${o.status}`).join('\\n');
      const a = document.createElement('a');
      a.href = URL.createObjectURL(new Blob([csv], {type:'text/csv'}));
      a.download = 'orders-{{safeRelease}}.csv';
      a.click();
    }
    function addQaOrder(e) {
      e.preventDefault();
      const id = Number(document.getElementById('qaId').value);
      const cust = document.getElementById('qaCust').value.trim();
      const status = document.getElementById('qaStatus').value;
      qaOrders.push({id, cust, status});
      document.getElementById('qaMsg').innerHTML = `<span class="ok">Validated QA test order #${id} (${cust})</span>`;
      document.getElementById('qaRows').innerHTML = qaOrders.map(x => `<tr><td>#${x.id}</td><td>${x.cust}</td><td><span class="pill ${x.status}">${x.status}</span></td><td><span class="ok">PASS</span></td></tr>`).join('');
      return false;
    }
    async function probe(path) {
      const t0 = performance.now();
      const r = await fetch(path);
      const ms = Math.round(performance.now() - t0);
      const txt = await r.text();
      document.getElementById('apiOut').textContent = `HTTP ${r.status} (${ms} ms) — ${path}\\n\\n${txt}`;
    }
    loadOrders();
  </script>
</body>
</html>
""";
    return Results.Content(html, "text/html");
});

app.Run();
