using MiniHelpdesk.Web.Models;
using MiniHelpdesk.Web.Repositories;
using MiniHelpdesk.Web.ViewModels;

namespace MiniHelpdesk.Web.Services;

public class TicketService : ITicketService
{
    private readonly ITicketRepository _ticketRepository;

    public TicketService(ITicketRepository ticketRepository)
    {
        _ticketRepository = ticketRepository;
    }

    public async Task<IReadOnlyCollection<Ticket>> GetAllAsync()
    {
        return await _ticketRepository.GetAllAsync();
    }

    public async Task<Ticket?> GetAsync(int id)
    {
        return await _ticketRepository.GetAsync(id);
    }

    public async Task<Ticket> CreateAsync(CreateTicketViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Title))
        {
            throw new ArgumentException("Title is required.", nameof(model));
        }

        if (string.IsNullOrWhiteSpace(model.FirstCommentContent))
        {
            throw new ArgumentException("First comment is required.", nameof(model));
        }

        var ticket = new Ticket
        {
            Title = model.Title.Trim(),
            Description = model.Description.Trim(),
            Status = TicketStatus.Open
        };

        var comment = new TicketComment
        {
            Author = string.IsNullOrWhiteSpace(model.Author) ? "Anonymous" : model.Author.Trim(),
            Content = model.FirstCommentContent.Trim()
        };

        return await _ticketRepository.CreateWithCommentAsync(ticket, comment);
    }

    public async Task CloseAsync(int id)
    {
        await _ticketRepository.CloseAsync(id);
    }
}
