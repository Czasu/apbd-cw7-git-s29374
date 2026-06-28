using Microsoft.Data.SqlClient;
using MiniHelpdesk.Web.Models;

namespace MiniHelpdesk.Web.Repositories;

public class TicketRepository : ITicketRepository
{
    private readonly string _connectionString;

    public TicketRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Missing DefaultConnection connection string.");
    }

    public async Task<IReadOnlyCollection<Ticket>> GetAllAsync()
    {
        var tickets = new List<Ticket>();

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = """
            SELECT Id, Title, Description, Status, CreatedAt
            FROM dbo.Tickets
            ORDER BY CreatedAt DESC
            """;

        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            tickets.Add(ReadTicket(reader));
        }

        return tickets;
    }

    public async Task<Ticket?> GetAsync(int id)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        const string ticketSql = """
            SELECT Id, Title, Description, Status, CreatedAt
            FROM dbo.Tickets
            WHERE Id = @Id
            """;

        Ticket? ticket = null;

        await using (var command = new SqlCommand(ticketSql, connection))
        {
            command.Parameters.AddWithValue("@Id", id);
            await using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                ticket = ReadTicket(reader);
            }
        }

        if (ticket is null)
        {
            return null;
        }

        const string commentsSql = """
            SELECT Id, TicketId, Author, Content, CreatedAt
            FROM dbo.TicketComments
            WHERE TicketId = @TicketId
            ORDER BY CreatedAt ASC
            """;

        await using (var command = new SqlCommand(commentsSql, connection))
        {
            command.Parameters.AddWithValue("@TicketId", id);
            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                ticket.Comments.Add(ReadComment(reader));
            }
        }

        return ticket;
    }

    public async Task<Ticket> CreateWithCommentAsync(Ticket ticket, TicketComment comment)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            var createdAt = DateTime.UtcNow;

            const string insertTicketSql = """
                INSERT INTO dbo.Tickets (Title, Description, Status, CreatedAt)
                OUTPUT INSERTED.Id
                VALUES (@Title, @Description, @Status, @CreatedAt)
                """;

            await using (var command = new SqlCommand(insertTicketSql, connection, (SqlTransaction)transaction))
            {
                command.Parameters.AddWithValue("@Title", ticket.Title);
                command.Parameters.AddWithValue("@Description", ticket.Description);
                command.Parameters.AddWithValue("@Status", ticket.Status);
                command.Parameters.AddWithValue("@CreatedAt", createdAt);

                ticket.Id = (int)(await command.ExecuteScalarAsync()
                    ?? throw new InvalidOperationException("Ticket insert did not return an id."));
                ticket.CreatedAt = createdAt;
            }

            const string insertCommentSql = """
                INSERT INTO dbo.TicketComments (TicketId, Author, Content, CreatedAt)
                OUTPUT INSERTED.Id
                VALUES (@TicketId, @Author, @Content, @CreatedAt)
                """;

            await using (var command = new SqlCommand(insertCommentSql, connection, (SqlTransaction)transaction))
            {
                command.Parameters.AddWithValue("@TicketId", ticket.Id);
                command.Parameters.AddWithValue("@Author", comment.Author);
                command.Parameters.AddWithValue("@Content", comment.Content);
                command.Parameters.AddWithValue("@CreatedAt", createdAt);

                comment.Id = (int)(await command.ExecuteScalarAsync()
                    ?? throw new InvalidOperationException("Comment insert did not return an id."));
                comment.TicketId = ticket.Id;
                comment.CreatedAt = createdAt;
            }

            ticket.Comments.Add(comment);
            await transaction.CommitAsync();

            return ticket;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task CloseAsync(int id)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        const string sql = """
            UPDATE dbo.Tickets
            SET Status = @Status
            WHERE Id = @Id
            """;

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);
        command.Parameters.AddWithValue("@Status", TicketStatus.Closed);
        await command.ExecuteNonQueryAsync();
    }

    private static Ticket ReadTicket(SqlDataReader reader)
    {
        return new Ticket
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            Title = reader.GetString(reader.GetOrdinal("Title")),
            Description = reader.GetString(reader.GetOrdinal("Description")),
            Status = reader.GetString(reader.GetOrdinal("Status")),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
        };
    }

    private static TicketComment ReadComment(SqlDataReader reader)
    {
        return new TicketComment
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            TicketId = reader.GetInt32(reader.GetOrdinal("TicketId")),
            Author = reader.GetString(reader.GetOrdinal("Author")),
            Content = reader.GetString(reader.GetOrdinal("Content")),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
        };
    }
}
