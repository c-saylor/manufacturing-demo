using ManufacturingDemo.Shared;

namespace ManufacturingDemo.Simulator;

public class SimulatedMetric(string name, string unit, double target, double noise)
{
    public string Name { get; } = name;
    public string Unit { get; } = unit;
    private double _value = target;

    public double Next()
    {
        var pull = (target - _value) * 0.1;
        var jitter = (Random.Shared.NextDouble() * 2 - 1) * noise;
        _value += pull + jitter;
        return Math.Round(_value, 2);
    }
}

public class SimulatedMachine(
    string code,
    double faultChancePerTick,
    string[] faultReasons,
    params SimulatedMetric[] metrics)
{
    public string Code { get; } = code;
    public MachineStatus Status { get; private set; } = MachineStatus.Running;
    private DateTimeOffset? _downUntil;

    public StatusChange? UpdateStatus(DateTimeOffset now)
    {
        if (Status == MachineStatus.Down && now >= _downUntil)
        {
            Status = MachineStatus.Running;
            _downUntil = null;
            return new StatusChange(Code, Status, null, now);
        }

        if (Status == MachineStatus.Running && Random.Shared.NextDouble() < faultChancePerTick)
        {
            Status = MachineStatus.Down;
            _downUntil = now.AddSeconds(Random.Shared.Next(15, 60));
            var reason = faultReasons[Random.Shared.Next(faultReasons.Length)];
            return new StatusChange(Code, Status, reason, now);
        }

        return null;
    }

    public IEnumerable<TelemetryReading> ReadSensors(DateTimeOffset now)
    {
        if (Status != MachineStatus.Running)
            yield break;

        foreach (var metric in metrics)
            yield return new TelemetryReading(Code, metric.Name, metric.Next(), metric.Unit, now);    
    }
}