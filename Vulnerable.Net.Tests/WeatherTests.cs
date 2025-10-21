using System.Net.Http.Json;
using System.Threading.Tasks;
using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using System.IO;
using Microsoft.Data.Sqlite;
using System.Linq;

public class WeatherTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    public WeatherTests(WebApplicationFactory<Program> factory) => _factory = factory;

    [Fact]
    public async Task WeatherEndpoint_StoresRecordAndReturnsHash()
    {
        var client = _factory.CreateClient();
        var zip = "10001";
        var resp = await client.GetFromJsonAsync<System.Text.Json.JsonElement>($"/weather?zip={zip}");
        Assert.True(resp.TryGetProperty("zip", out var z) && z.GetString() == zip);
        Assert.True(resp.TryGetProperty("hash", out var h) && !string.IsNullOrEmpty(h.GetString()));

        // Check DB file exists and contains a row for the zip
        var dbFile = Path.Combine(Directory.GetCurrentDirectory(), "vulnerable_net.db");
        Assert.True(File.Exists(dbFile));
        using var conn = new SqliteConnection($"Data Source={dbFile}");
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT count(*) FROM weather WHERE zip = '10001'";
        var count = (long)cmd.ExecuteScalar();
        Assert.True(count >= 1);
    }
}
