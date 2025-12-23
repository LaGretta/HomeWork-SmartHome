using Microsoft.EntityFrameworkCore;
using SmartHome.Models;

namespace SmartHome.Controllers;

public class SmartDbContext : DbContext
{
    public SmartDbContext(DbContextOptions<SmartDbContext> options) : base(options) {}
    
    public DbSet<Device> Devices { get; set; }
}