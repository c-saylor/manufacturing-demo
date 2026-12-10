namespace ManufacturingDemo.Web.Data;

public class TelemetryRecord
{
    public long Id { get; set; }
    public int MachineId { get; set; }
    public Machine Machine { get; set; } = null!;
    public required string Metric { get; set; }
    public double Value { get; set; }
    public required string Unit { get; set; }
    public DateTimeOffset Timestamp { get; set; }
}