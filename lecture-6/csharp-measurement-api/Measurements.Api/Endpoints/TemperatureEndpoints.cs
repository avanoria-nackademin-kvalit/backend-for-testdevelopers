using Measurements.Api.Models;
using Measurements.Api.Services;

namespace Measurements.Api.Endpoints;

public static class TemperatureEndpoints
{
    public static IEndpointRouteBuilder MapTemperatureEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/measurements/temperature");

        group.MapPost("", async (Measurement measurement, MeasurementService service, CancellationToken ct) => 
        {
            var status = await service.AddTemperatureAsync(measurement, ct);
            return status == 201 ? Results.Created() : Results.Problem();
        });

        group.MapGet("", async (MeasurementService service, CancellationToken ct) => 
        {
            var (status, measurements) = await service.GetTemperatureHistoryAsync(ct);
            return status == 200 ? Results.Ok(measurements) : Results.NoContent();
        });
        
        group.MapGet("/latest", async (MeasurementService service, CancellationToken ct) => 
        {
            var (status, measurement) = await service.GetLatestTemperatureAsync(ct);
            return status == 200 ? Results.Ok(measurement) : Results.NotFound();
        });

        return endpoints;
    }
}
