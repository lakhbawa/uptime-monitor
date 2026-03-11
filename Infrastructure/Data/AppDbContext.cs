using Microsoft.EntityFrameworkCore;
using Monitor = UptimeMonitor.Core.Models;

namespace UptimeMonitor.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }
    public DbSet<Monitor.Monitor> Monitors { get; set; }
    
    public DbSet<Monitor.User> Users { get; set; }
}