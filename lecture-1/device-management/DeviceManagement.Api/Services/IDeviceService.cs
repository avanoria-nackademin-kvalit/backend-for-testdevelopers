using DeviceManagement.Api.Models;

namespace DeviceManagement.Api.Services;

public interface IDeviceService
{
    CreateDeviceResult CreateDevice(CreateDeviceRequest request);
    IReadOnlyList<Device> GetDevices();

    DeviceResult GetDeviceById(string deviceId);
    DeviceResult GetDeviceByName(string deviceName);
}