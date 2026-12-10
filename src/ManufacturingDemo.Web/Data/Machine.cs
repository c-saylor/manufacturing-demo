using ManufacturingDemo.Shared;

namespace ManufacturingDemo.Web.Data;

public class Machine
{
    public int Id { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }
    public MachineType Type { get; set; }
    public MachineStatus Status { get; set; } = MachineStatus.Idle;

    public List<TelemetryRecord> Telemetry { get; set; } = [];
    public List<DowntimeEvent> DowntimeEvents { get; set; } = [];
}