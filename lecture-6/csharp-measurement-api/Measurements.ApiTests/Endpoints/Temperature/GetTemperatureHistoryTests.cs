using Measurements.Api.Models;
using System.Net;

namespace Measurements.ApiTests.Endpoints.Temperature;

public class GetTemperatureHistoryTests : ApiTestBase
{
    [Fact]
    public async Task ShouldReturnEmptyCollection_WhenNoMeasurementsExist()
    {
        var cancellationToken = CancellationToken;

        var response = await Client.GetAsync(Endpoint, cancellationToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var measurements = await response.Content.ReadFromJsonAsync<List<Measurement>>(cancellationToken);
        Assert.NotNull(measurements);
        Assert.Empty(measurements);
    }

    [Fact]
    public async Task ShouldReturnCollection_WhenMeasurementsExist()
    {
        var cancellationToken = CancellationToken;
        var expected = new Measurement { DeviceId = "test-device", Value = 22.5m, Unit = "°C", Timestamp = DateTimeOffset.UtcNow };
        await Client.PostAsJsonAsync(Endpoint, expected, cancellationToken);
 
        var response = await Client.GetAsync(Endpoint, cancellationToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var measurements = await response.Content.ReadFromJsonAsync<List<Measurement>>(cancellationToken);
        Assert.NotNull(measurements);
        Assert.Single(measurements);

        var measurement = measurements[0];
        Assert.NotNull(measurement);
        Assert.Equal(expected.DeviceId, measurement.DeviceId);
        Assert.Equal(expected.Value, measurement.Value);
        Assert.Equal(expected.Unit, measurement.Unit);
        Assert.Equal(expected.Timestamp, measurement.Timestamp);
    }
}
