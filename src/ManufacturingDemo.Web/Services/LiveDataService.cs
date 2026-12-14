using ManufacturingDemo.Shared;

namespace ManufacturingDemo.Web.Services;

// keeps recent readings in memory and notifies open dashboards
public class LiveDataService
{
    private const int HistoryLength = 60;

    private readonly Dictionary<(string Machine, string Metric), TelemetryReading> _latest = new();
    private readonly Dictionary<(string Machine, string Metric), Queue<double>> _history = new();
    private readonly Lock _lock = new();

    public event Action? ReadingsUpdated;
    public event Action<StatusChange>? StatusChanged;

    public void PublishReadings(IReadOnlyList<TelemetryReading> readings)
    {
        lock (_lock)
        {
            foreach (var reading in readings)
            {
                var key = (reading.MachineCode, reading.Metric);
                _latest[key] = reading;

                if (!_history.TryGetValue(key, out var queue))
                    _history[key] = queue = new Queue<double>();

                queue.Enqueue(reading.Value);
                if (queue.Count > HistoryLength)
                    queue.Dequeue();
            }
        }   
        ReadingsUpdated?.Invoke();
    }

    public void PublishStatus(StatusChange change) => StatusChanged?.Invoke(change);

    public IReadOnlyList<MetricSnapshot> GetMetrics(string machineCode)
    {
        lock (_lock)
        {
            return _latest
                .Where(kv => kv.Key.Machine == machineCode)
                .OrderBy(kv => kv.Key.Metric)
                .Select(kv => new MetricSnapshot(kv.Key.Metric, kv.Value.Value, kv.Value.Unit, _history[kv.Key].ToArray()))
                .ToList();
        }
    }
}

public record MetricSnapshot(string Metric, double Value, string Unit, double[] History);