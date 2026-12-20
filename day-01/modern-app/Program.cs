var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var release = File.ReadAllText(Path.Combine(app.Environment.ContentRootPath, "release.txt")).Trim();

app.MapGet("/health", () => Results.Ok(new { status = "ok", release }));
app.MapGet("/api/orders", () => Results.Ok(new[] { new { id = 101, status = "Ready" }, new { id = 102, status = "Pending" } }));
app.MapGet("/", () =>
{
    var safeRelease = System.Net.WebUtility.HtmlEncode(release);
    var html = $$"""
<!doctype html>
<html lang="en">
<head>
  <meta charset="utf-8" />
  <meta name="viewport" content="width=device-width,initial-scale=1" />
  <title>OrderDesk</title>
  <style>
    :root{--bg:#f1f5f9;--card:#ffffff;--ink:#0f172a;--muted:#475569;--blue:#0078d4;--border:#dbe4f0;--ok:#15803d;--warn:#b45309}
    *{box-sizing:border-box}
    body{margin:0;font-family:"Segoe UI",system-ui,sans-serif;background:var(--bg);color:var(--ink)}
    header{background:linear-gradient(135deg,#0f172a 0%,#1e3a5f 100%);color:#fff;padding:18px 28px;display:flex;align-items:center;justify-content:space-between;gap:16px;flex-wrap:wrap}
    .brand{display:flex;align-items:center;gap:12px}
    h1{margin:0;font-size:24px;font-weight:700;letter-spacing:-.01em}
    .badge{background:var(--blue);color:#fff;padding:4px 12px;border-radius:999px;font-size:12px;font-weight:600}
    nav{display:flex;gap:10px;flex-wrap:wrap}
    nav a{color:#e2e8f0;text-decoration:none;font-size:14px;padding:7px 14px;border:1px solid rgba(255,255,255,.22);border-radius:8px;transition:.15s}
    nav a:hover{background:rgba(255,255,255,.12)}
    main{max-width:960px;margin:24px auto;padding:0 16px;display:grid;gap:18px}
    .kpis{display:grid;grid-template-columns:repeat(auto-fit,minmax(200px,1fr));gap:14px}
    .card{background:var(--card);border:1px solid var(--border);border-radius:12px;padding:18px;box-shadow:0 2px 6px rgba(15,23,42,.05)}
    .card h2{margin:0 0 6px;font-size:12px;color:var(--muted);text-transform:uppercase;letter-spacing:.06em}
    .num{font-size:26px;font-weight:700}
    .ok{color:var(--ok)} .warn{color:var(--warn)}
    .toolbar{display:flex;gap:10px;flex-wrap:wrap;align-items:center;justify-content:space-between;margin-bottom:14px}
    input,select,button{padding:8px 12px;border:1px solid var(--border);border-radius:8px;font-size:14px;background:#fff}
    button{background:var(--blue);color:#fff;border-color:var(--blue);cursor:pointer;font-weight:600}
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
    </nav>
  </header>
  <main>
    <section class="kpis">
      <div class="card"><h2>Total Orders</h2><div id="kTotal" class="num">--</div></div>
      <div class="card"><h2>Ready to Ship</h2><div id="kReady" class="num ok">--</div></div>
      <div class="card"><h2>Pending Review</h2><div id="kPending" class="num warn">--</div></div>
    </section>
    <section class="card">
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
        </div>
      </div>
      <table>
        <thead><tr><th>Order ID</th><th>Status</th><th>Environment</th></tr></thead>
        <tbody id="rows"><tr><td colspan="3">Loading orders...</td></tr></tbody>
      </table>
    </section>
  </main>
  <footer>OrderDesk &middot; Azure App Service (.NET 10) &middot; Release {{safeRelease}}</footer>
  <script>
    let orders = [];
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
    loadOrders();
  </script>
</body>
</html>
""";
    return Results.Content(html, "text/html");
});

app.Run();
