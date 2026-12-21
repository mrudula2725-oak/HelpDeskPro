namespace HelpDeskPro.API.Models;

public class TicketStatusHistory()
{
    public int Id { get; set; }

    public int TicketId { get; set; }

    public int ChangedBy { get; set; }

    public string? OldStatus { get; set; }

    public string NewStatus { get; set; } = string.Empty;

    public string? ChangeNote { get; set; }

    public DateTime ChangedAt { get; set; }
}
