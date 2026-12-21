namespace HelpDeskPro.API.DTOs;

public class DashboardSummaryResponse
{
    public int TotalTickets { get; set; }
    public int OpenTickets { get; set; }
    public int AssignedTickets { get; set; }
    public int InProgressTickets { get; set; }
    public int ResolvedTickets { get; set; }
    public int ClosedTickets { get; set; }

    public int TotalUsers { get; set; }
    public int TotalAgents { get; set; }
    public int TotalEmployees { get; set; }

    public int UnassignedTickets { get; set; }
    public int UnreadNotifications { get; set; }
}