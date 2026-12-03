namespace DeviceManagement.Api.Models;

public record CreateDeviceResult
(
    ResultStatus Status,
    Device? Device = null
);
