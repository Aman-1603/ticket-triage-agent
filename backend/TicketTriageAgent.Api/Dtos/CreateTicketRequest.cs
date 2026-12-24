namespace TicketTriageAgent.Api.Dtos;

// What the user sends when they create a ticket.
public class CreateTicketRequest
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
}
