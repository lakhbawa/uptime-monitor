using System.ComponentModel.DataAnnotations;

namespace UptimeMonitor.API.Models;

public class Monitor
{
    public Guid Id { get; set; }
    [Required]
    [MaxLength(100)]
    public required string Title { get; set; }
    
    public User User { get; set; }
}