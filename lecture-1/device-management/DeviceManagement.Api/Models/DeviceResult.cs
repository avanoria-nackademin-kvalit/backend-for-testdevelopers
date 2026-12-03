namespace DeviceManagement.Api.Models;

public record DeviceResult
(
    ResultStatus Status,
    Device? Device = null
);