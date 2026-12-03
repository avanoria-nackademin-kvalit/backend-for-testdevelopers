namespace DeviceManagement.Api.Models;

public enum ResultStatus
{
    FOUND = 200,
    CREATED = 201,
    INVALID = 400,
    NOT_FOUND = 404,
    ALREADY_EXISTS = 409,
    FAILED = 500,
}
