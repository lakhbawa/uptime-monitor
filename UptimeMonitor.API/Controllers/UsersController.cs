using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UptimeMonitor.Infrastructure.Data;
using UptimeMonitor.Core.Models;

namespace UptimeMonitor.API.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class UsersController(AppDbContext context) : Controller
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<User>>> GetUsers()
    {
        var users = await context.Users.ToListAsync();

        return users;
    }


    [HttpPost]
    public async Task<ActionResult<User>> CreateUser(User user)
    {
        user.Id = Guid.NewGuid();
        context.Users.Add(user);

        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
    }

    [HttpGet]
    [Route("{id}")]
    public async Task<ActionResult<User>> GetUser(Guid id)
    {
        var user = await context.Users.FindAsync(id);
        if (user == null)
        {
            return BadRequest();
        }
        return user;
    }
}