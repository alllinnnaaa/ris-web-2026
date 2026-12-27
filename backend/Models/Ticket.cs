namespace backend.Models;

public class Ticket
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "New";
    public int MeterId { get; set; }
    public int? CreatedByUserId { get; set; }
    public int? AssigneeUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public TicketStatusLookup? StatusInfo { get; set; }
}