using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UptimeMonitor.Infrastructure.Data;
using UptimeMonitor.API.Requests;
using Models = UptimeMonitor.Core.Models;

namespace UptimeMonitor.API.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class MonitorsController : Controller
{
    private readonly AppDbContext _context;
    public MonitorsController(AppDbContext context)
    {
        _context = context;

    }
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Models.Monitor>>> GetMonitors()
    {
        var monitors = await _context.Monitors.Include(m => m.User).ToListAsync();

        return monitors;
    }

    [HttpPost]
    public async Task<ActionResult<Models.Monitor>> CreateMonitor(CreateMonitorRequest monitorRequest)
    {
        var user = await _context.Users.FindAsync(monitorRequest.UserId);
        if (user == null)
        {
            return BadRequest();
        }
        
        var monitor = new Models.Monitor()
        {
            Id = Guid.NewGuid(),
            Title = monitorRequest.Title,
            User = user,
            Target = monitorRequest.Target
        };
        _context.Monitors.Add(monitor);

        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetMonitor), new { id = monitor.Id}, monitor);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Models.Monitor>> GetMonitor(Guid id)
    {
        var monitor = await _context.Monitors.Where(item => item.Id.Equals(id)).FirstOrDefaultAsync();

        if (monitor == null)
        {
            return NotFound();

        }
        return monitor;
    }
}