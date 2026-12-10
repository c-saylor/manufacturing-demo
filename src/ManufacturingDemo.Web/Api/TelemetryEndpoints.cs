using ManufacturingDemo.Shared;
using ManufacturingDemo.Web.Data;
using ManufacturingDemo.Web.Services;
using Microsoft.EntityFrameworkCore;

namespace ManufacturingDemo.Web.Api;

public static class TelemetryEndpoints
{
    public static void MapTelemetryApi(this WebApplication app)
    {
        var api = app.MapGroup("/api");

        api.MapGet("/machines", async (IDbContextFactory<ManufacturingDbContext> dbFactory) =>
        {
            await using var db = await dbFactory.CreateDbContextAsync();
            return await db.Machines
                .OrderBy(m => m.Id)
                .Select(m => new { m.Code, m.Name, m.Type, m.Status })
                .ToListAsync();
        });

        api.MapPost("/telemetry", async (List<TelemetryReading> readings, TelemetryIngestionService ingestion) =>
        {
            if (readings.Count == 0)
                return Results.BadRequest("No readings supplied.");

            var result = await ingestion.IngestReadingsAsync(readings);
            return result.Success
                ? Results.Accepted(value: new { received = result.Count })
                : Results.BadRequest(result.Error);
        });

        api.MapPost("/status", async (StatusChange change, TelemetryIngestionService ingestion) =>
        {
            var result = await ingestion.ApplyStatusChangeAsync(change);
            return result.Success ? Results.NoContent() : Results.BadRequest(result.Error);
        });
    }
}