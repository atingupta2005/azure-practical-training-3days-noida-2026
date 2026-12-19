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
app.MapGet("/", () => Results.Content("<!doctype html><html><head><title>OrderDesk</title></head><body><h1>OrderDesk</h1><a href='/api/orders'>View orders</a></body></html>","text/html"));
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
