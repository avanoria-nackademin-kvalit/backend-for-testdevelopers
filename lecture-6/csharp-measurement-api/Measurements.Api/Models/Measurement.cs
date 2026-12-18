namespace Measurements.Api.Models;

public class Measurement
{
    public required string DeviceId { get; set; }
    public required decimal Value { get; set; }
    public required string Unit { get; set; }
    public required DateTimeOffset Timestamp { get; set; }
}