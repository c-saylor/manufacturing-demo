using ManufacturingDemo.Shared;
using ManufacturingDemo.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace ManufacturingDemo.Web.Services;

public class TelemetryIngestionService(IDbContextFactory<ManufacturingDbContext> dbFactory, LiveDataService live)
{
    public async Task<IngestResult> IngestReadingsAsync(IReadOnlyList<TelemetryReading> readings)
    {
        await using var db = await dbFactory.CreateDbContextAsync();

        // Look up all machine IDs in one query instead of one query per reading
        var codes = readings.Select(r => r.MachineCode).Distinct().ToList();
        var machineIds = await db.Machines
            .Where(m => codes.Contains(m.Code))
            .ToDictionaryAsync(m => m.Code, m => m.Id);

        var unknown = codes.Where(c => !machineIds.ContainsKey(c)).ToList();
        if (unknown.Count > 0)
            return IngestResult.Fail($"Unknown machine code(s): {string.Join(", ", unknown)}");

        db.TelemetryRecords.AddRange(readings.Select(r => new TelemetryRecord
        {
            MachineId = machineIds[r.MachineCode],
            Metric = r.Metric,
            Value = r.Value,
            Unit = r.Unit,
            Timestamp = r.Timestamp.ToUniversalTime()
        }));

        await db.SaveChangesAsync();
        live.PublishReadings(readings);
        return IngestResult.Ok(readings.Count);
    }

    public async Task<IngestResult> ApplyStatusChangeAsync(StatusChange change)
    {
        await using var db = await dbFactory.CreateDbContextAsync();

        var machine = await db.Machines.SingleOrDefaultAsync(m => m.Code == change.MachineCode);
        if (machine is null)
            return IngestResult.Fail($"Unknown machine code: {change.MachineCode}");

        if (machine.Status == change.Status)
            return IngestResult.Ok(0); // no change, nothing to do

        var timestamp = change.Timestamp.ToUniversalTime();

        if (change.Status == MachineStatus.Down)
        {
            // Machine just went down: open a downtime event
            db.DowntimeEvents.Add(new DowntimeEvent
            {
                MachineId = machine.Id,
                StartedAt = timestamp,
                Reason = change.Reason
            });
        }
        else if (machine.Status == MachineStatus.Down)
        {
            // Machine recovered: close the open downtime event
            var openEvent = await db.DowntimeEvents
                .Where(d => d.MachineId == machine.Id && d.EndedAt == null)
                .OrderByDescending(d => d.StartedAt)
                .FirstOrDefaultAsync();

            if (openEvent is not null)
                openEvent.EndedAt = timestamp;
        }

        machine.Status = change.Status;
        await db.SaveChangesAsync(); // status + downtime saved together, or not at all
        live.PublishStatus(change);
        return IngestResult.Ok(1);
    }
}

public record IngestResult(bool Success, int Count, string? Error)
{
    public static IngestResult Ok(int count) => new(true, count, null);
    public static IngestResult Fail(string error) => new(false, 0, error);
}