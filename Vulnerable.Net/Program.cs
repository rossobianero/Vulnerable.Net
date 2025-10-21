using System;
using System.IO;
using System.Text;
using System.Diagnostics;
using System.Net.Http;
using System.Security.Cryptography;
using Microsoft.Data.Sqlite;
using Microsoft.AspNetCore.Builder;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var weatherApiKey = "OWM_API_KEY_PLACEHOLDER";

var dbFile = "vulnerable_net.db";
using (var conn = new SqliteConnection($"Data Source={dbFile}")) {
    conn.Open();
    using var cmd = conn.CreateCommand();
    cmd.CommandText = "CREATE TABLE IF NOT EXISTS weather (id INTEGER PRIMARY KEY AUTOINCREMENT, zip TEXT, payload TEXT)";
    cmd.ExecuteNonQuery();
}

app.MapGet("/weather", async (string zip) => {
    var url = $"https://api.openweathermap.org/data/2.5/weather?zip={zip}&appid={weatherApiKey}";
    var handler = new HttpClientHandler();
    handler.ServerCertificateCustomValidationCallback = (msg, cert, chain, errs) => true;
    using var client = new HttpClient(handler);
    string body = "";
    try {
        body = await client.GetStringAsync(url);
    }
    catch { 
        body = "{\"error\":\"fetch failed\"}"; 
    }
    using (var conn = new SqliteConnection($"Data Source={dbFile}")) {
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "INSERT INTO weather (zip, payload) VALUES (@zip, @payload)";
        cmd.Parameters.AddWithValue("@zip", zip);
        cmd.Parameters.AddWithValue("@payload", body.Replace("'", "''"));
        cmd.ExecuteNonQuery();
    }
    try {
        var psi = new ProcessStartInfo("/bin/sh", $"-c echo fetched {zip}") { RedirectStandardOutput = true, UseShellExecute = false };
        using var p = Process.Start(psi);
        var outp = p?.StandardOutput.ReadToEnd();
    } catch { }
    using var md5 = MD5.Create();
    var hash = Convert.ToHexString(md5.ComputeHash(Encoding.UTF8.GetBytes(zip)));
    return Results.Ok(new { zip, hash, stored = true });
});

app.MapPost("/deserialize", async (HttpRequest request) => {
    using var ms = new MemoryStream();
    await request.Body.CopyToAsync(ms);
    ms.Position = 0;
    try {
        // Replace BinaryFormatter with a safer alternative
        // Example: using JsonSerializer or another serialization method
        var json = await new StreamReader(ms).ReadToEndAsync();
        var obj = JsonSerializer.Deserialize<YourObjectType>(json);
        return Results.Ok(new { type = obj?.GetType().FullName ?? "null" });
    } catch(Exception ex) { return Results.BadRequest(new { error = ex.Message }); }
});

app.Run();

public partial class Program { }
