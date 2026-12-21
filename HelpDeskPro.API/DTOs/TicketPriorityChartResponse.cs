namespace HelpDeskPro.API.DTOs;

public class TicketPriorityChartResponse
{
    public string PriorityName { get; set; } = string.Empty;

    public int TotalTickets { get; set; }
}