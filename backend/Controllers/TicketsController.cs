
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

    public TicketsController(
        ITicketService service,
        AppDbContext db)
    {
        _service = service;
        _db = db;
    }

    [HttpGet]
    public ActionResult<IEnumerable<TicketResponse>> GetAll()
    {
        var tickets = _service.GetAll()
            .Select(ToResponse);

        return Ok(tickets);
    }

    [HttpGet("{id:int}")]
    public ActionResult<TicketResponse> GetById(int id)
    {
        var ticket = _service.GetById(id);

        if (ticket == null)
        {
            return NotFound(new
            {
                error = $"Заявка с id={id} не найдена"
            });
        }

        return Ok(ToResponse(ticket));
    }

    [HttpPost]
    [Authorize(Roles = "dispatcher")]
    public ActionResult<TicketResponse> Create(
        [FromBody] CreateTicketRequest request)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        var ticket = _service.Create(request, userId.Value);

        return CreatedAtAction(
            nameof(GetById),
            new { id = ticket.Id },
            ToResponse(ticket)
        );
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
                error = "Указанный пользователь не является инженером."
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

        return Ok(ToResponse(ticket));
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
        {
            return Forbid();
        }

        var result = _service.ChangeStatus(
            id,
            request.Status
        );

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

        return Ok(ToResponse(result.Ticket));
    }

    private int? GetCurrentUserId()
    {
        var value = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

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
