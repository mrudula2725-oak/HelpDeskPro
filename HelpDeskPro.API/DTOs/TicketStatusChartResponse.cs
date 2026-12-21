namespace HelpDeskPro.API.DTOs;

public class TicketStatusChartResponse
{
    public string Status { get; set; } = string.Empty;

    public int TotalTickets { get; set; }
}