using HelpDeskPro.API.DTOs;
using System.Collections.Generic;
namespace HelpDeskPro.API.Services;

public interface IDashboardService
{
    Task<DashboardSummaryResponse> GetAdminDashboardAsync();

    Task<DashboardSummaryResponse> GetAgentDashboardAsync(
        int agentId);

    Task<DashboardSummaryResponse> GetEmployeeDashboardAsync(
        int employeeId);

    Task<List<TicketPriorityChartResponse>> GetTicketPriorityChartAsync();

    Task<List<TicketCategoryChartResponse>> GetTicketCategoryChartAsync();

    Task<List<MonthlyTicketChartResponse>> GetMonthlyTicketChartAsync();

    Task<List<TicketStatusChartResponse>> GetTicketStatusChartAsync();
}