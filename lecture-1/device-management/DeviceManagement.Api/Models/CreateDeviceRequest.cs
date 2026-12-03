namespace DeviceManagement.Api.Models;

public record CreateDeviceRequest
(
    string DeviceName,
    string Location
);
