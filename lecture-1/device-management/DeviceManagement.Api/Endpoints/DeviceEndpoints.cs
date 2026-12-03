using DeviceManagement.Api.Models;
using DeviceManagement.Api.Services;
using System.Net.NetworkInformation;

namespace DeviceManagement.Api.Endpoints;

public static class DeviceEndpoints
{
    public static IEndpointRouteBuilder MapDeviceEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/devices");

        group.MapPost("", CreateDevice);
        group.MapGet("", GetAllDevices);
        group.MapGet("/{deviceId}", GetDeviceById);

        return endpoints;
    }

    private static IResult CreateDevice(CreateDeviceRequest request, IDeviceService service)
    {
        // Normalize & Validate
        if (request == null)
            return Results.BadRequest("Invalid data");

        if (string.IsNullOrWhiteSpace(request.DeviceName.Trim()))
            return Results.BadRequest("DeviceName is required");

        if (string.IsNullOrWhiteSpace(request.Location.Trim()))
            return Results.BadRequest("Location is required");

        // Delegate
        var result = service.CreateDevice(request);

        switch (result.Status)
        {
            case ResultStatus.CREATED:
                return Results.Created("", result.Device);

            case ResultStatus.ALREADY_EXISTS:
                return Results.Conflict();

            case ResultStatus.INVALID:
                return Results.BadRequest();

            case ResultStatus.NOT_FOUND:
                return Results.NotFound("Device was not saved");

            case ResultStatus.FAILED:
                return Results.Problem("Unable to create device");
            
            default:
                return Results.Problem("Unable to create device");
        }
    }

    private static IResult GetAllDevices(IDeviceService service)
    {
        var result = service.GetDevices();
        return Results.Ok(result);
    }

    private static IResult GetDeviceById(string deviceId, IDeviceService service)
    {
        if (string.IsNullOrWhiteSpace(deviceId.Trim()))
            return Results.BadRequest("Device Id is required");

        var result = service.GetDeviceById(deviceId);
        
        switch (result.Status)
        {
            case ResultStatus.INVALID:
                return Results.BadRequest();

            case ResultStatus.NOT_FOUND:
                return Results.NotFound("Device was not found");

            case ResultStatus.FAILED:
                return Results.Problem("Unable to get device");

            case ResultStatus.FOUND:
                return Results.Ok(result.Device);

            default:
                return Results.Problem("Unable to get device");
        }
    }
}
