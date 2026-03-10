using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UptimeMonitor.API.Data;
using Models = UptimeMonitor.API.Models;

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
        var monitors = await _context.Monitors.ToListAsync();

        return monitors;
    }

    [HttpPost]
    public async Task<ActionResult<Models.Monitor>> CreateMonitor(Models.Monitor monitor)
    {
        monitor.Id = Guid.NewGuid();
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