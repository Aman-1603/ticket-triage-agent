using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketTriageAgent.Api.Data;
using TicketTriageAgent.Api.Dtos;
using TicketTriageAgent.Api.Models;

namespace TicketTriageAgent.Api.Controllers;

[ApiController]
[Route("api/tickets")]
public class TicketsController : ControllerBase
{
    private readonly AppDbContext _db;

    // ASP.NET Core passes the database connection in for us. This is called dependency injection.
    public TicketsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<Ticket>>> GetAll()
    {
        // await means "ask the database and wait for the answer without freezing the app."
        var tickets = await _db.Tickets.ToListAsync();
        return Ok(tickets);
    }

    [HttpPost]
    public async Task<ActionResult<Ticket>> Create(CreateTicketRequest request)
    {
        var ticket = new Ticket
        {
            Title = request.Title,
            Description = request.Description,
            Category = "Other",      // placeholder until AI triage (Step 4)
            Priority = "Medium",     // placeholder until AI triage (Step 4)
            Summary = request.Title, // placeholder until AI triage (Step 4)
            CreatedAt = DateTime.UtcNow
        };

        _db.Tickets.Add(ticket);
        await _db.SaveChangesAsync();

        return Ok(ticket);
    }
}
