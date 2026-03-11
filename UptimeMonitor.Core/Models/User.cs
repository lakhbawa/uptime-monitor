namespace UptimeMonitor.Core.Models;

public class User
{
    public Guid Id { get; set; }

    public string Name { get; set; }

    public ICollection<Monitor> Monitors;
}