namespace HelpDeskPro.API.DTOs;

public class TicketCategoryChartResponse
{
    public string CategoryName { get; set; } = string.Empty;

    public int TotalTickets { get; set; }
}