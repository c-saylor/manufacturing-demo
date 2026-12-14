using ManufacturingDemo.Shared;
using Microsoft.Extensions.Options;

namespace ManufacturingDemo.Simulator;

public class Worker(
    ManufacturingApiClient api,
    IOptions<SimulatorOptions> options,
    ILogger<Worker> logger) : BackgroundService
{
    private readonly List<SimulatedMachine> _machines =
    [
        new("FURN-01", 0.0, [],
            new SimulatedMetric("Temperature", "C", 1450, 3),
            new SimulatedMetric("GasFlow", "Nm3/h", 850, 10)),
        new("BUSH-01", 0.005, ["Bushing flooding", "Thermocouple fault"],
            new SimulatedMetric("Temperature", "C", 1250, 2),
            new SimulatedMetric("Throughput", "kg/h", 45, 0.8)),
        new("BUSH-02", 0.005, ["Bushing flooding", "Thermocouple fault"],
            new SimulatedMetric("Temperature", "C", 1255, 2),
            new SimulatedMetric("Throughput", "kg/h", 44, 0.8)),
        new("WIND-01", 0.02, ["Filament break", "Doff delay"],
            new SimulatedMetric("Speed", "m/min", 2800, 25),
            new SimulatedMetric("Tension", "g", 35, 1.5)),
        new("WIND-02", 0.02, ["Filament break", "Doff delay"],
            new SimulatedMetric("Speed", "m/min", 2750, 25),
            new SimulatedMetric("Tension", "g", 34, 1.5)),
    ];

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var settings = options.Value;
        logger.LogInformation("Simulating {Count} machines every {Interval}s, sending to {Api}",
            _machines.Count, settings.IntervalSeconds, settings.ApiBaseUrl);

        //begin with every machine running
        foreach (var machine in _machines)
        {
            var change = new StatusChange(machine.Code, machine.Status, null, DateTimeOffset.UtcNow);
            await TrySendAsync(() => api.SendStatusAsync(change, stoppingToken));
        }

        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(settings.IntervalSeconds));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            var now = DateTimeOffset.UtcNow;

            foreach (var machine in _machines)
            {
                var change = machine.UpdateStatus(now);
                if (change is null) continue;

                logger.LogInformation("{Machine} is now {Status} ({Reason})", machine.Code, change.Status, change.Reason ?? "no reason");
                await TrySendAsync(() => api.SendStatusAsync(change, stoppingToken));
            }

            var readings = _machines.SelectMany(m => m.ReadSensors(now)).ToList();
            if (readings.Count > 0)
                await TrySendAsync(() => api.SendReadingsAsync(readings, stoppingToken));
        }
    }

    private async Task TrySendAsync(Func<Task> send)
    {
        try
        {
            await send();
        }
        catch (HttpRequestException ex)
        {
            logger.LogWarning("API call failed: {Message}. Will try again next tick.", ex.Message);
        }
    }
}