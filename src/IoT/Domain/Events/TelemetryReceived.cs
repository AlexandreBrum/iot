namespace iot.src.IoT.Domain.Events;

public record TelemetryReceived
{
    public Guid DeviceId { get; init; }
    public string Metric { get; init; } // ex: "temperature"
    public double Value { get; init; }
    public DateTime Timestamp { get; init; }
}