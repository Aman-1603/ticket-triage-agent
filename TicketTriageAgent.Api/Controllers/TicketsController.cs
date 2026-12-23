using Microsoft.AspNetCore.Mvc;
using TicketTriageAgent.Api.Models;

namespace TicketTriageAgent.Api.Controllers;

[ApiController]
[Route("api/tickets")]
public class TicketsController : ControllerBase
{
    [HttpGet]
    public ActionResult<List<Ticket>> GetAll()
    {
        var tickets = new List<Ticket>
        {
            new Ticket { Id = 1, Title = "Charged twice", Description = "Billed two times this month", Category = "Billing", Priority = "High", Summary = "Duplicate charge", CreatedAt = DateTime.UtcNow },
            new Ticket { Id = 2, Title = "Cannot log in", Description = "Password reset email never arrives", Category = "Account", Priority = "Urgent", Summary = "Password reset email missing", CreatedAt = DateTime.UtcNow },
            new Ticket { Id = 3, Title = "Dark mode request", Description = "Would like a dark theme", Category = "Other", Priority = "Low", Summary = "Feature request for dark theme", CreatedAt = DateTime.UtcNow }
        };

        return Ok(tickets);
    }
}