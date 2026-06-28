using MiniHelpdesk.Web.Models;

namespace MiniHelpdesk.Web.Repositories;

public interface ITicketRepository
{
    Task<IReadOnlyCollection<Ticket>> GetAllAsync();
    Task<Ticket?> GetAsync(int id);
    Task<Ticket> CreateWithCommentAsync(Ticket ticket, TicketComment comment);
    Task CloseAsync(int id);
}
