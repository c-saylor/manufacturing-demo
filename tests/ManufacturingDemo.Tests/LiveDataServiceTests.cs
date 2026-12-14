using ManufacturingDemo.Shared;
using ManufacturingDemo.Web.Services;

namespace ManufacturingDemo.Tests;

public class LiveDataServiceTests
{
    [Fact]
    public void PublishReadings_KeepsOnlyMostRecent60Values()
    {
        var live = new LiveDataService();
        var start = DateTimeOffset.UtcNow;

        for (var i = 0; i < 100; i++)
            live.PublishReadings([new TelemetryReading("WIND-01", "Speed", i, "m/min", start.AddSeconds(i * 2))]);

        var metric = Assert.Single(live.GetMetrics("WIND-01"));
        Assert.Equal(60, metric.History.Length);
        Assert.Equal(40, metric.History[0]);   // oldest kept value
        Assert.Equal(99, metric.Value);        // latest value
    }
}