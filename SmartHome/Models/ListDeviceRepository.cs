namespace SmartHome.Models;

public class ListDeviceRepository: IDeviceRepository
{
    public List<Device> _devices = new List<Device>()
    {
        new Device { Id = 1, Name = "Smart Lamp", PowerConsumption = 10, IsOn = false },
    };
    public List<Device> GetAll()
    {
        return _devices;
    }

    public Device GetById(int id)
    {
        var  device = _devices.FirstOrDefault(d => d.Id == id);
        return device;
    }

    public Device Add(Device device)
    {
        device.Id = _devices.Any() ? _devices.Max(d => d.Id) + 1 : 1;
        _devices.Add(device);
        return device;
    }

    public Device Update(Device device)
    {
        _devices.Remove(device);
        _devices.Add(device);
        return device;
    }
}