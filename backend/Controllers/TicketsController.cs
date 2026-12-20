using backend.Dtos;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/tickets")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _service;

    public TicketsController(ITicketService service)
    {
        _service = service;
    }

    // Получение всех заявок
    [HttpGet]
    public ActionResult<IEnumerable<TicketResponse>> GetAll()
    {
        var tickets = _service.GetAll()
            .Select(ToResponse);

        return Ok(tickets);
    }

    // Получение одной заявки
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

    // Создание заявки
    [HttpPost]
    public ActionResult<TicketResponse> Create(
        [FromBody] CreateTicketRequest request)
    {
        var ticket = _service.Create(request);

        return CreatedAtAction(
            nameof(GetById),
            new { id = ticket.Id },
            ToResponse(ticket)
        );
    }

    // Назначение исполнителя
    [HttpPatch("{id:int}/assignee")]
    public ActionResult<TicketResponse> AssignAssignee(
        int id,
        [FromBody] AssignAssigneeRequest request)
    {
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

    // Изменение статуса
    [HttpPatch("{id:int}/status")]
    public ActionResult<TicketResponse> ChangeStatus(
        int id,
        [FromBody] ChangeTicketStatusRequest request)
    {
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

    // Преобразование модели в DTO ответа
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