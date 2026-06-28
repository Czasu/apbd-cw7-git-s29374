using MiniHelpdesk.Web.Models;
using MiniHelpdesk.Web.ViewModels;

namespace MiniHelpdesk.Web.Services;

public interface ITicketService
{
    Task<IReadOnlyCollection<Ticket>> GetAllAsync();
    Task<Ticket?> GetAsync(int id);
    Task<Ticket> CreateAsync(CreateTicketViewModel model);
    Task CloseAsync(int id);
}