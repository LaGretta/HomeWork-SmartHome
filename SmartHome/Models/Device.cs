namespace SmartHome.Models;

public class Device
{
    public int Id  { get; set; }
    public string Name { get; set; }
    public bool IsOn { get; set; }
    public int PowerConsumption  { get; set; }
}