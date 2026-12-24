using Microsoft.EntityFrameworkCore;
using TicketTriageAgent.Api.Models;

namespace TicketTriageAgent.Api.Data;

// The DbContext is the connection to the filing cabinet.
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // One DbSet is one table. This one is the Tickets table.
    public DbSet<Ticket> Tickets => Set<Ticket>();
}
