var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var release = File.ReadAllText(Path.Combine(app.Environment.ContentRootPath, "release.txt")).Trim();
app.MapGet("/health", () => Results.Ok(new { status = "ok", release }));
app.MapGet("/api/orders", () => Results.Ok(new[] { new { id = 101, status = "Ready" }, new { id = 102, status = "Pending" } }));
app.MapGet("/", () => Results.Content("<!doctype html><html><head><title>OrderDesk</title></head><body><h1>OrderDesk</h1><p>Release: " + System.Net.WebUtility.HtmlEncode(release) + "</p><a href='/api/orders'>View orders</a></body></html>", "text/html"));
app.Run();
