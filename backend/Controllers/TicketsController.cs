
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using backend.Data;
using backend.Dtos;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/tickets")]
[Authorize]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _service;
    private readonly AppDbContext _db;

    public TicketsController(ITicketService service, AppDbContext db)
    {
        _service = service;
        _db = db;
    }

    [HttpGet("current-user")]
    public ActionResult GetCurrentUser()
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        return Ok(new
        {
            id = userId.Value,
            role = User.FindFirstValue(ClaimTypes.Role)
        });
    }

    [HttpGet("engineers")]
    [Authorize(Roles = "dispatcher")]
    public async Task<ActionResult> GetEngineers()
    {
        var engineers = await _db.Users
            .AsNoTracking()
            .Where(u => u.Role == "engineer")
            .OrderBy(u => u.FullName)
            .Select(u => new
            {
                id = u.Id,
                fullName = u.FullName,
                username = u.Username
            })
            .ToListAsync();

        return Ok(engineers);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TicketResponse>>> GetAll()
    {
        var tickets = await _db.Tickets
            .AsNoTracking()
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new TicketResponse
            {
                Id = t.Id,
                Number = t.Number,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                MeterId = t.MeterId,
                CreatedByUserId = t.CreatedByUserId,
                AssigneeUserId = t.AssigneeUserId,
                AssigneeName = t.AssigneeUserId == null
                    ? null
                    : _db.Users
                        .Where(u => u.Id == t.AssigneeUserId)
                        .Select(u => u.FullName)
                        .FirstOrDefault(),
                CreatedAt = t.CreatedAt
            })
            .ToListAsync();

        return Ok(tickets);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TicketResponse>> GetById(int id)
    {
        var ticket = await _db.Tickets
            .AsNoTracking()
            .Where(t => t.Id == id)
            .Select(t => new TicketResponse
            {
                Id = t.Id,
                Number = t.Number,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                MeterId = t.MeterId,
                CreatedByUserId = t.CreatedByUserId,
                AssigneeUserId = t.AssigneeUserId,
                AssigneeName = t.AssigneeUserId == null
                    ? null
                    : _db.Users
                        .Where(u => u.Id == t.AssigneeUserId)
                        .Select(u => u.FullName)
                        .FirstOrDefault(),
                CreatedAt = t.CreatedAt
            })
            .FirstOrDefaultAsync();

        if (ticket == null)
        {
            return NotFound(new
            {
                error = $"Заявка с id={id} не найдена"
            });
        }

        return Ok(ticket);
    }

    [HttpPost]
    [Authorize(Roles = "dispatcher")]
    public async Task<ActionResult<TicketResponse>> Create(
        [FromBody] CreateTicketRequest request)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        var meterExists = await _db.Meters
            .AnyAsync(m => m.Id == request.MeterId);

        if (!meterExists)
        {
            return BadRequest(new
            {
                error = "Счётчик с указанным идентификатором не найден.",
                field = "meterId"
            });
        }

        try
        {
            var ticket = _service.Create(request, userId.Value);

            return CreatedAtAction(
                nameof(GetById),
                new { id = ticket.Id },
                ToResponse(ticket)
            );
        }
        catch (ValidationException ex)
        {
            return BadRequest(new
            {
                error = ex.Message,
                field = ex.Data["field"]?.ToString()
            });
        }
    }

    [HttpPatch("{id:int}/assignee")]
    [Authorize(Roles = "dispatcher")]
    public async Task<ActionResult<TicketResponse>> AssignAssignee(
        int id,
        [FromBody] AssignAssigneeRequest request)
    {
        var engineerExists = await _db.Users.AnyAsync(
            u => u.Id == request.AssigneeUserId &&
                 u.Role == "engineer");

        if (!engineerExists)
        {
            return BadRequest(new
            {
                error = "Указанный пользователь не является инженером.",
                field = "assigneeUserId"
            });
        }

        var existingTicket = await _db.Tickets
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id);

        if (existingTicket == null)
        {
            return NotFound(new
            {
                error = $"Заявка с id={id} не найдена"
            });
        }

        if (existingTicket.AssigneeUserId != null)
        {
            return Conflict(new
            {
                error = "У этой заявки уже назначен исполнитель."
            });
        }

        var ticket = _service.AssignAssignee(
            id,
            request.AssigneeUserId
        );

        if (ticket == null)
        {
            return NotFound(new
            {
                error = $"Заявка с id={id} не найдена"
            });
        }

        var engineerName = await _db.Users
            .Where(u => u.Id == request.AssigneeUserId)
            .Select(u => u.FullName)
            .FirstOrDefaultAsync();

        var response = ToResponse(ticket);
        response.AssigneeName = engineerName;

        return Ok(response);
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "engineer")]
    public ActionResult<TicketResponse> ChangeStatus(
        int id,
        [FromBody] ChangeTicketStatusRequest request)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        var existingTicket = _service.GetById(id);

        if (existingTicket == null)
        {
            return NotFound(new
            {
                error = $"Заявка с id={id} не найдена"
            });
        }

        if (existingTicket.AssigneeUserId != userId.Value)
            return Forbid();

        var result = _service.ChangeStatus(id, request.Status);

        if (result.Ticket == null)
        {
            return NotFound(new
            {
                error = $"Заявка с id={id} не найдена"
            });
        }

        if (result.Error != null)
        {
            return Conflict(new
            {
                error = result.Error
            });
        }

        var response = ToResponse(result.Ticket);
        response.AssigneeName = _db.Users
            .Where(u => u.Id == result.Ticket.AssigneeUserId)
            .Select(u => u.FullName)
            .FirstOrDefault();

        return Ok(response);
    }

    private int? GetCurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return int.TryParse(value, out var userId)
            ? userId
            : null;
    }

    private static TicketResponse ToResponse(Ticket ticket)
    {
        return new TicketResponse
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
