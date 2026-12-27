
using System.ComponentModel.DataAnnotations;
using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public interface ITicketService
{
    string Name { get; }

    IReadOnlyList<Ticket> GetAll();

    Ticket? GetById(int id);

    Ticket Create(CreateTicketRequest request, int createdByUserId);

    Ticket? AssignAssignee(int id, int assigneeUserId);

    (Ticket? Ticket, string? Error) ChangeStatus(
        int id,
        string newStatus
    );
}

public class TicketService : ITicketService
{
    private readonly AppDbContext _context;

    public TicketService(AppDbContext context)
    {
        _context = context;
    }

    public string Name => "TicketService (PostgreSQL + EF Core)";

    public IReadOnlyList<Ticket> GetAll()
    {
        return _context.Tickets
            .AsNoTracking()
            .OrderByDescending(t => t.CreatedAt)
            .ToList();
    }

    public Ticket? GetById(int id)
    {
        return _context.Tickets
            .AsNoTracking()
            .FirstOrDefault(t => t.Id == id);
    }

    public Ticket Create(
        CreateTicketRequest request,
        int createdByUserId)
    {
        var title = request.Title?.Trim() ?? string.Empty;
        var description = request.Description?.Trim() ?? string.Empty;

        // Проверяем данные до обращения к базе.
        if (title.Length < 5 || title.Length > 80)
        {
            var exception = new ValidationException(
                "Заголовок должен быть от 5 до 80 символов."
            );
            exception.Data["field"] = "title";
            throw exception;
        }

        if (description.Length < 10 || description.Length > 500)
        {
            var exception = new ValidationException(
                "Описание должно быть от 10 до 500 символов."
            );
            exception.Data["field"] = "description";
            throw exception;
        }

        if (request.MeterId <= 0)
        {
            var exception = new ValidationException(
                "Идентификатор счётчика должен быть больше нуля."
            );
            exception.Data["field"] = "meterId";
            throw exception;
        }

        using var transaction = _context.Database.BeginTransaction();

        // Дополнительно проверяем существование счётчика.
        var meterExists = _context.Meters
            .Any(m => m.Id == request.MeterId);

        if (!meterExists)
        {
            var exception = new ValidationException(
                "Счётчик с указанным идентификатором не найден."
            );
            exception.Data["field"] = "meterId";
            throw exception;
        }

        var year = DateTime.UtcNow.Year;
        var prefix = $"АН-{year}-";

        // Блокируем генерацию номеров для текущего года.
        var lockKey = 20260000L + year;

        _context.Database.ExecuteSqlInterpolated(
            $"SELECT pg_advisory_xact_lock({lockKey})"
        );

        // Получаем существующие номера заявок текущего года.
        var existingNumbers = _context.Tickets
            .Where(t => t.Number.StartsWith(prefix))
            .Select(t => t.Number)
            .ToList();

        var maxNumber = existingNumbers
            .Select(number =>
            {
                var suffix = number.Substring(prefix.Length);

                return int.TryParse(suffix, out var value)
                    ? value
                    : 0;
            })
            .DefaultIfEmpty(0)
            .Max();

        var nextNumber = maxNumber + 1;

        var ticket = new Ticket
        {
            Number = $"{prefix}{nextNumber:D4}",
            Title = title,
            Description = description,
            MeterId = request.MeterId,
            Status = "New",
            AssigneeUserId = null,
            CreatedByUserId = createdByUserId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Tickets.Add(ticket);
        _context.SaveChanges();

        transaction.Commit();

        return ticket;
    }

    public Ticket? AssignAssignee(int id, int assigneeUserId)
    {
        var ticket = _context.Tickets
            .FirstOrDefault(t => t.Id == id);

        if (ticket == null)
            return null;

        ticket.AssigneeUserId = assigneeUserId;

        _context.SaveChanges();

        return ticket;
    }

    public (Ticket? Ticket, string? Error) ChangeStatus(
        int id,
        string newStatus)
    {
        var ticket = _context.Tickets
            .FirstOrDefault(t => t.Id == id);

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
                ticket,
                $"Переход из {ticket.Status} в {newStatus} запрещён"
            );
        }

        if (newStatus == "InProgress" &&
            ticket.AssigneeUserId == null)
        {
            return (
                ticket,
                "Нельзя перевести заявку в InProgress без назначенного исполнителя"
            );
        }

        ticket.Status = newStatus;

        _context.SaveChanges();

        return (ticket, null);
    }
}
