namespace ManufacturingDemo.Shared
{
    // sensor reading
    public record TelemetryReading(
        string MachineCode,
        string Metric,
        double Value,
        string Unit,
        DateTimeOffset Timestamp);

    // machine state change
    public record StatusChange(
        string MachineCode,
        MachineStatus Status,
        string? Reason,
        DateTimeOffset Timestamp);
}