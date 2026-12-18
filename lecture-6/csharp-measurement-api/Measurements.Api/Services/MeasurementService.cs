using Measurements.Api.Models;

namespace Measurements.Api.Services;

public class MeasurementService
{
    private readonly List<Measurement> _measurements = [];

    public async Task<(int statusCode, IEnumerable<Measurement>)> GetTemperatureHistoryAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        return (200, _measurements);
    }

    public async Task<(int statusCode, Measurement? measurement)> GetLatestTemperatureAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        var latest = _measurements.OrderBy(m => m.Timestamp).FirstOrDefault();

        return latest is null ? (404, null) : (200, latest);
    }

    public async Task<int> AddTemperatureAsync(Measurement measurement, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        _measurements.Add(measurement);
        return 201;
    }
}
