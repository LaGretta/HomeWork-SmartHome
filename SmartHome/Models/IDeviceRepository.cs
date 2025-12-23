namespace SmartHome.Models;

public interface IDeviceRepository
{
    List<Device> GetAll();
    Device? GetById(int id);
    Device Add(Device device);
    Device Update(Device device);
}