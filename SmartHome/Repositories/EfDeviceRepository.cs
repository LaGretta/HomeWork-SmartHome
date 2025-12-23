using SmartHome.Controllers;
using SmartHome.Models;

namespace SmartHome.Repositories;

public class EfDeviceRepository : IDeviceRepository
{
    private readonly SmartDbContext _db;
    
    public EfDeviceRepository(SmartDbContext db)
    {
        _db = db;
    }

    public List<Device> GetAll()
    {
        return _db.Devices.ToList();
    }

    public Device GetById(int id)
    {
        return _db.Devices.FirstOrDefault(d => d.Id == id);
    }

    public Device Add(Device device)
    {
        _db.Devices.Add(device);
        _db.SaveChanges();
        return device;
    }

    public Device Update(Device device)
    {
        _db.Update(device);
        _db.SaveChanges();
        return device;
    }
}