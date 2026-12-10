namespace MetricsApi.Api;

public class MeasurementService
{
    private readonly List<TemperatureMeasurement> _measurements = [];

    public TemperatureMeasurement? Add(TemperatureMeasurement measurement)
    {
        if (_measurements.Any(x => x.Id == measurement.Id))
            return null;

        _measurements.Add(measurement);
        return measurement;
    }

    public TemperatureMeasurement? GetById(string id) => _measurements.FirstOrDefault(x => x.Id == id);
    public IReadOnlyList<TemperatureMeasurement> GetAll() => _measurements;
}
