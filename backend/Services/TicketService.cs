using backend.Dtos;
using backend.Models;

namespace backend.Services;

public interface ITicketService
{
    string Name { get; }

    IReadOnlyList<Ticket> GetAll();

    Ticket? GetById(int id);

    Ticket Create(CreateTicketRequest request);

    Ticket? AssignAssignee(int id, int assigneeUserId);

    (Ticket? Ticket, string? Error) ChangeStatus(
        int id,
        string newStatus
    );
}

public class TicketService : ITicketService
{
    private readonly List<Ticket> _tickets = new();

    private readonly object _lock = new();

    private int _nextId = 1;

    public string Name => "TicketService (in-memory, ЛР8)";

    public IReadOnlyList<Ticket> GetAll()
    {
        lock (_lock)
        {
            return _tickets
                .Select(Copy)
                .ToList();
        }
    }

    public Ticket? GetById(int id)
    {
        lock (_lock)
        {
            var ticket = _tickets.FirstOrDefault(x => x.Id == id);

            return ticket == null ? null : Copy(ticket);
        }
    }

    public Ticket Create(CreateTicketRequest request)
    {
        lock (_lock)
        {
            int id = _nextId++;

            var ticket = new Ticket
            {
                Id = id,
                Number = $"АН-{DateTime.UtcNow.Year}-{id:0000}",
                Title = request.Title.Trim(),
                Description = request.Description.Trim(),
                MeterId = request.MeterId,
                Status = "New",
                AssigneeUserId = null,
                CreatedByUserId = null,
                CreatedAt = DateTime.UtcNow
            };

            _tickets.Add(ticket);

            return Copy(ticket);
        }
    }

    public Ticket? AssignAssignee(int id, int assigneeUserId)
    {
        lock (_lock)
        {
            var ticket = _tickets.FirstOrDefault(x => x.Id == id);

            if (ticket == null)
                return null;

            ticket.AssigneeUserId = assigneeUserId;

            return Copy(ticket);
        }
    }

    public (Ticket? Ticket, string? Error) ChangeStatus(
        int id,
        string newStatus)
    {
        lock (_lock)
        {
            var ticket = _tickets.FirstOrDefault(x => x.Id == id);

            if (ticket == null)
                return (null, null);

            bool allowed = (ticket.Status, newStatus) switch
            {
                ("New", "InProgress") => true,
                ("New", "Cancelled") => true,
                ("InProgress", "Closed") => true,
                ("InProgress", "Cancelled") => true,
                _ => false
            };

            if (!allowed)
            {
                return (
                    Copy(ticket),
                    $"Переход из {ticket.Status} в {newStatus} запрещён"
                );
            }

            if (newStatus == "InProgress" &&
                ticket.AssigneeUserId == null)
            {
                return (
                    Copy(ticket),
                    "Нельзя перевести заявку в InProgress без назначенного исполнителя"
                );
            }

            ticket.Status = newStatus;

            return (Copy(ticket), null);
        }
    }

    private static Ticket Copy(Ticket ticket)
    {
        return new Ticket
        {
            Id = ticket.Id,
            Number = ticket.Number,
            Title = ticket.Title,
            Description = ticket.Description,
            Status = ticket.Status,
            MeterId = ticket.MeterId,
            CreatedByUserId = ticket.CreatedByUserId,
            AssigneeUserId = ticket.AssigneeUserId,
            CreatedAt = ticket.CreatedAt
        };
    }
}