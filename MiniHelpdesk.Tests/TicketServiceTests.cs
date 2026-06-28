using MiniHelpdesk.Web.Models;
using MiniHelpdesk.Web.Repositories;
using MiniHelpdesk.Web.Services;
using MiniHelpdesk.Web.ViewModels;

namespace MiniHelpdesk.Tests;

public class TicketServiceTests
{
    [Fact]
    public async Task CreateAsync_WithValidData_CreatesTicketWithFirstComment()
    {
        var repository = new FakeTicketRepository();
        var service = new TicketService(repository);

        var ticket = await service.CreateAsync(new CreateTicketViewModel
        {
            Title = "Cannot log in",
            Description = "User cannot log in to the system.",
            Author = "Anna",
            FirstCommentContent = "Password reset did not help."
        });

        Assert.Equal("Cannot log in", ticket.Title);
        Assert.Equal(TicketStatus.Open, ticket.Status);
        Assert.Single(ticket.Comments);
        Assert.Equal("Password reset did not help.", ticket.Comments[0].Content);
    }

    [Fact]
    public async Task CreateAsync_WithEmptyTitle_ThrowsValidationErrorAndDoesNotSave()
    {
        var repository = new FakeTicketRepository();
        var service = new TicketService(repository);

        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(new CreateTicketViewModel
        {
            Title = "",
            Description = "Missing title.",
            Author = "Anna",
            FirstCommentContent = "First comment."
        }));

        Assert.Empty(await repository.GetAllAsync());
    }

    [Fact]
    public async Task CloseAsync_ChangesTicketStatusToClosed()
    {
        var repository = new FakeTicketRepository();
        var service = new TicketService(repository);

        var ticket = await service.CreateAsync(new CreateTicketViewModel
        {
            Title = "Printer problem",
            Description = "Printer is offline.",
            Author = "Jan",
            FirstCommentContent = "Checked cable connection."
        });

        await service.CloseAsync(ticket.Id);

        var closedTicket = await service.GetAsync(ticket.Id);
        Assert.NotNull(closedTicket);
        Assert.Equal(TicketStatus.Closed, closedTicket.Status);
    }

    private sealed class FakeTicketRepository : ITicketRepository
    {
        private readonly List<Ticket> _tickets = [];
        private int _nextTicketId = 1;
        private int _nextCommentId = 1;

        public Task<IReadOnlyCollection<Ticket>> GetAllAsync()
        {
            return Task.FromResult<IReadOnlyCollection<Ticket>>(_tickets);
        }

        public Task<Ticket?> GetAsync(int id)
        {
            return Task.FromResult(_tickets.SingleOrDefault(ticket => ticket.Id == id));
        }

        public Task<Ticket> CreateWithCommentAsync(Ticket ticket, TicketComment comment)
        {
            ticket.Id = _nextTicketId++;
            ticket.CreatedAt = DateTime.UtcNow;

            comment.Id = _nextCommentId++;
            comment.TicketId = ticket.Id;
            comment.CreatedAt = ticket.CreatedAt;

            ticket.Comments.Add(comment);
            _tickets.Add(ticket);

            return Task.FromResult(ticket);
        }

        public Task CloseAsync(int id)
        {
            var ticket = _tickets.Single(ticket => ticket.Id == id);
            ticket.Status = TicketStatus.Closed;
            return Task.CompletedTask;
        }
    }
}
