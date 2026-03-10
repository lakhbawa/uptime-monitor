using System.ComponentModel.DataAnnotations;
using UptimeMonitor.API.Enums;

namespace UptimeMonitor.API.Models;

public class Monitor
{
    public Guid Id { get; set; }
    [Required]
    [MaxLength(100)]
    public required string Title { get; set; }

    public MonitorTypesEnum Type { get; set; } = MonitorTypesEnum.Http;

    public User User { get; set; } = null!;
    
    public Guid UserId { get; set; }
    
    [Required]
    [MaxLength(500)]
    public required string Target { get; set; }

    public int Port { get; set; } = 80;

    public int IntervalSeconds { get; set; } = 10;

    public int TimeoutSeconds { get; set; } = 30;

    public MonitorStatusTypesEnum Status { get; set; } = MonitorStatusTypesEnum.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
}