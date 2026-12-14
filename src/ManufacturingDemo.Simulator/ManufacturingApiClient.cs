using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using ManufacturingDemo.Shared;

namespace ManufacturingDemo.Simulator;

public class ManufacturingApiClient(HttpClient http)
{
    private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public async Task SendReadingsAsync(IReadOnlyList<TelemetryReading> readings, CancellationToken ct)
    {
        var response = await http.PostAsJsonAsync("api/telemetry", readings, JsonOptions, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task SendStatusAsync(StatusChange change, CancellationToken ct)
    {
        var response = await http.PostAsJsonAsync("api/status", change, JsonOptions, ct);
        response.EnsureSuccessStatusCode();
    }
}