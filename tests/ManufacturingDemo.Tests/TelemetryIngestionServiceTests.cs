using ManufacturingDemo.Shared;
using ManufacturingDemo.Web.Services;

namespace ManufacturingDemo.Tests;

public class TelemetryIngestionServiceTests
{
    private static readonly DateTimeOffset T0 = new(2026, 12, 14, 8, 0, 0, TimeSpan.Zero);

    private readonly TestDbContextFactory _dbFactory = new();
    private readonly TelemetryIngestionService _service;

    public TelemetryIngestionServiceTests()
    {
        _service = new TelemetryIngestionService(_dbFactory, new LiveDataService());
    }

    [Fact]
    public async Task ApplyStatusChange_MachineGoesDown_OpensDowntimeEvent()
    {
        var result = await _service.ApplyStatusChangeAsync(
            new StatusChange("WIND-01", MachineStatus.Down, "Filament break", T0));

        Assert.True(result.Success);
        await using var db = _dbFactory.CreateDbContext();
        var evt = Assert.Single(db.DowntimeEvents);
        Assert.Equal(T0, evt.StartedAt);
        Assert.Null(evt.EndedAt);
        Assert.Equal("Filament break", evt.Reason);
        Assert.Equal(MachineStatus.Down, db.Machines.Single(m => m.Code == "WIND-01").Status);
    }

    [Fact]
    public async Task ApplyStatusChange_MachineRecovers_ClosesOpenDowntimeEvent()
    {
        await _service.ApplyStatusChangeAsync(new StatusChange("WIND-01", MachineStatus.Down, "Doff delay", T0));
        await _service.ApplyStatusChangeAsync(new StatusChange("WIND-01", MachineStatus.Running, null, T0.AddMinutes(3)));

        await using var db = _dbFactory.CreateDbContext();
        var evt = Assert.Single(db.DowntimeEvents);
        Assert.Equal(T0.AddMinutes(3), evt.EndedAt);
        Assert.Equal(TimeSpan.FromMinutes(3), evt.Duration);
    }

    [Fact]
    public async Task ApplyStatusChange_DuplicateDown_DoesNotOpenSecondEvent()
    {
        await _service.ApplyStatusChangeAsync(new StatusChange("WIND-01", MachineStatus.Down, "Filament break", T0));
        await _service.ApplyStatusChangeAsync(new StatusChange("WIND-01", MachineStatus.Down, "Filament break", T0.AddSeconds(2)));

        await using var db = _dbFactory.CreateDbContext();
        Assert.Single(db.DowntimeEvents);
    }

    [Fact]
    public async Task ApplyStatusChange_UnknownMachine_ReturnsFailureAndSavesNothing()
    {
        var result = await _service.ApplyStatusChangeAsync(
            new StatusChange("NOPE-99", MachineStatus.Down, null, T0));

        Assert.False(result.Success);
        Assert.Contains("NOPE-99", result.Error!);
        await using var db = _dbFactory.CreateDbContext();
        Assert.Empty(db.DowntimeEvents);
    }

    [Fact]
    public async Task IngestReadings_BatchWithUnknownMachine_RejectsWholeBatch()
    {
        var readings = new List<TelemetryReading>
        {
            new("FURN-01", "Temperature", 1450, "C", T0),
            new("NOPE-99", "Temperature", 1450, "C", T0)
        };

        var result = await _service.IngestReadingsAsync(readings);

        Assert.False(result.Success);
        await using var db = _dbFactory.CreateDbContext();
        Assert.Empty(db.TelemetryRecords);
    }

    [Fact]
    public async Task IngestReadings_ValidBatch_StoresAllReadings()
    {
        var readings = new List<TelemetryReading>
        {
            new("FURN-01", "Temperature", 1450.5, "C", T0),
            new("WIND-01", "Speed", 2800, "m/min", T0)
        };

        var result = await _service.IngestReadingsAsync(readings);

        Assert.True(result.Success);
        Assert.Equal(2, result.Count);
        await using var db = _dbFactory.CreateDbContext();
        Assert.Equal(2, db.TelemetryRecords.Count());
    }
}