using System.ComponentModel.DataAnnotations;

namespace MetricsApi.Api;

public class TemperatureMeasurement
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    [Required] public string Value { get; set; } = string.Empty;
    [Required] public string Unit { get; set; } = string.Empty;
}
