using Measurements.Api.Models;
using System.Net;

namespace Measurements.ApiTests.Endpoints.Temperature;

public class GetLatestTemperatureTests : ApiTestBase
{
    private const string LatestEndpoint = $"{Endpoint}/latest";

    [Fact]
    public async Task ShouldReturn404_WhenNotMeasurementsExist()
    {
        var response = await Client.GetAsync(LatestEndpoint, CancellationToken);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        var data = await response.Content.ReadAsStringAsync(CancellationToken);
        Assert.Empty(data);
    }

    [Fact]
    public async Task ShouldReturnLatestMeasurement_WhenMeasurementsExist()
    {
        var now = DateTimeOffset.UtcNow;

        var expected = new Measurement { DeviceId = "test-device", Value = 22.5m, Unit = "°C", Timestamp = now };
        await Client.PostAsJsonAsync(Endpoint, expected, CancellationToken);

        var old = new Measurement { DeviceId = "test-device", Value = 20.5m, Unit = "°C", Timestamp = now.AddMinutes(-10) };
        await Client.PostAsJsonAsync(Endpoint, old, CancellationToken);

        var response = await Client.GetAsync(LatestEndpoint, CancellationToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var measurement = await response.Content.ReadFromJsonAsync<Measurement>(CancellationToken);
        Assert.NotNull(measurement);
        Assert.Equal(expected.DeviceId, measurement.DeviceId);
        Assert.Equal(expected.Value, measurement.Value);
        Assert.Equal(expected.Unit, measurement.Unit);
        Assert.Equal(expected.Timestamp, measurement.Timestamp);
    }
}
