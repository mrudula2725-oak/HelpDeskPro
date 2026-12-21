namespace HelpDeskPro.API.DTOs;

public class MonthlyTicketChartResponse
{
    public string Month { get; set; } = string.Empty;

    public int TotalTickets { get; set; }
}