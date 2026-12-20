using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

public class ChangeTicketStatusRequest
{
    [Required(ErrorMessage = "Статус обязателен")]
    [RegularExpression(
        "^(New|InProgress|Closed|Cancelled)$",
        ErrorMessage = "Недопустимый статус заявки")]
    public string Status { get; set; } = string.Empty;
}