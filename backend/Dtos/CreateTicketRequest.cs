
using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

public class CreateTicketRequest
{
    private string _title = string.Empty;
    private string _description = string.Empty;

    [Required(ErrorMessage = "Заголовок обязателен")]
    [StringLength(
        80,
        MinimumLength = 5,
        ErrorMessage = "Заголовок должен быть от 5 до 80 символов")]
    public string Title
    {
        get => _title;
        set => _title = value?.Trim() ?? string.Empty;
    }

    [Range(
        1,
        int.MaxValue,
        ErrorMessage = "Идентификатор счётчика должен быть больше нуля")]
    public int MeterId { get; set; }

    [Required(ErrorMessage = "Описание обязательно")]
    [StringLength(
        500,
        MinimumLength = 10,
        ErrorMessage = "Описание должно быть от 10 до 500 символов")]
    public string Description
    {
        get => _description;
        set => _description = value?.Trim() ?? string.Empty;
    }
}
