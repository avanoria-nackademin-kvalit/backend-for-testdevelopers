using DeviceManagement.Api.Models;

namespace DeviceManagement.Api.Services;

public class DeviceService : IDeviceService
{
    private readonly List<Device> _devices = [];

    public CreateDeviceResult CreateDevice(CreateDeviceRequest request)
    {
        // Normalize
        var deviceName = request.DeviceName.Trim();
        var location = request.Location.Trim();

        // Validate
        if (string.IsNullOrWhiteSpace(deviceName) || string.IsNullOrWhiteSpace(location))
            return new CreateDeviceResult(ResultStatus.INVALID);

        // Exists
        if (_devices.Any(d => d.DeviceName == deviceName))
            return new CreateDeviceResult(ResultStatus.ALREADY_EXISTS);

        // Delegate/Create
        var id = Guid.NewGuid();
        var device = new Device
        {
            Id = id,
            DeviceName = deviceName,
            Location = location
        };

        _devices.Add(device);

        // Validate
        if (!_devices.Any(d => d.Id == id))
            return new CreateDeviceResult(ResultStatus.NOT_FOUND);

        // Return
        return new CreateDeviceResult(ResultStatus.CREATED, device);
    }

    public DeviceResult GetDeviceById(string deviceId)
    {
        if (string.IsNullOrWhiteSpace(deviceId))
            return new DeviceResult(ResultStatus.INVALID);

        var id = new Guid(deviceId);
        var device = _devices.FirstOrDefault(x => x.Id == id);

        if (device is null)
            return new DeviceResult(ResultStatus.NOT_FOUND);

        return new DeviceResult(ResultStatus.FOUND, device);
    }

    public DeviceResult GetDeviceByName(string deviceName)
    {
        if (string.IsNullOrWhiteSpace(deviceName))
            return new DeviceResult(ResultStatus.INVALID);

        var device = _devices.FirstOrDefault(x => x.DeviceName == deviceName);

        if (device is null)
            return new DeviceResult(ResultStatus.NOT_FOUND);

        return new DeviceResult(ResultStatus.FOUND, device);
    }

    public IReadOnlyList<Device> GetDevices()
    {
        var devices = _devices.OrderBy(d => d.DeviceName).ToList();
        return devices;
    }
}
