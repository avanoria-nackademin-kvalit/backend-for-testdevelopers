using Measurements.Api.Models;
using System.Net;

namespace Measurements.ApiTests.Endpoints.Temperature;

public class AddTemperatureTests : ApiTestBase
{
    [Fact]
    public async Task ShouldReturn201_WhenMeasurementIsValid()
    {
        // arrange
        var cancellationToken = CancellationToken;
        var expected = new Measurement { DeviceId = "test-device", Value = 22.5m, Unit = "°C", Timestamp = DateTimeOffset.UtcNow };

        // act
        var response = await Client.PostAsJsonAsync(Endpoint, expected, cancellationToken);

        // assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task ShouldReturn400_WhenMeasurementIsInValid()
    {
        // arrange
        var cancellationToken = CancellationToken;
        var expected = new {};

        // act
        var response = await Client.PostAsJsonAsync(Endpoint, expected, cancellationToken);

        // assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
