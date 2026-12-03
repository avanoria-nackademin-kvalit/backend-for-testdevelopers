namespace DeviceManagement.Api.Models;

public class Device
{
    public Guid Id { get; set; }
    public string DeviceName { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
}
