namespace MiniHelpdesk.Web.Models;

public class Ticket
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = TicketStatus.Open;
    public DateTime CreatedAt { get; set; }
    public List<TicketComment> Comments { get; set; } = [];
}
