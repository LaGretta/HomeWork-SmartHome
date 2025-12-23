using Microsoft.AspNetCore.Mvc;
using SmartHome.Models;

namespace SmartHome.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DeviceController : ControllerBase
{
    private readonly IDeviceRepository _repository;
    
    public DeviceController(IDeviceRepository repository)
    {
        _repository = repository;
    }
    [HttpGet]
    public IActionResult GetAll() => Ok(_repository.GetAll());

    [HttpPost]
    public IActionResult Add([FromBody] Device device)
    {
        _repository.Add(device);
        return Ok();
    }
    
}