using HelpDeskPro.API.Data;
using HelpDeskPro.API.DTOs;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskPro.API.Services;

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _context;

    public DashboardService(AppDbContext context)
    {
        _context = context;
    }

    // ADMIN DASHBOARD
    public async Task<DashboardSummaryResponse> GetAdminDashboardAsync()
    {
        var tickets = _context.Tickets.AsNoTracking();

        return new DashboardSummaryResponse
        {
            TotalTickets = await tickets.CountAsync(),

            OpenTickets = await tickets.CountAsync(
                t => t.Status == "Open"),

            AssignedTickets = await tickets.CountAsync(
                t => t.Status == "Assigned"),

            InProgressTickets = await tickets.CountAsync(
                t => t.Status == "In Progress"),

            ResolvedTickets = await tickets.CountAsync(
                t => t.Status == "Resolved"),

            ClosedTickets = await tickets.CountAsync(
                t => t.Status == "Closed"),

            TotalUsers = await _context.Users.CountAsync(),

            TotalAgents = await _context.Users.CountAsync(
                u => u.RoleId == 2),

            TotalEmployees = await _context.Users.CountAsync(
                u => u.RoleId == 3),

            UnassignedTickets = await tickets.CountAsync(
                t => t.AssignedTo == null),

            UnreadNotifications = await _context.Notifications
                .CountAsync(n => !n.IsRead)
        };
    }

    // AGENT DASHBOARD
    public async Task<DashboardSummaryResponse> GetAgentDashboardAsync(
        int agentId)
    {
        var tickets = _context.Tickets
            .AsNoTracking()
            .Where(t => t.AssignedTo == agentId);

        return new DashboardSummaryResponse
        {
            TotalTickets = await tickets.CountAsync(),

            OpenTickets = await tickets.CountAsync(
                t => t.Status == "Open"),

            AssignedTickets = await tickets.CountAsync(
                t => t.Status == "Assigned"),

            InProgressTickets = await tickets.CountAsync(
                t => t.Status == "In Progress"),

            ResolvedTickets = await tickets.CountAsync(
                t => t.Status == "Resolved"),

            ClosedTickets = await tickets.CountAsync(
                t => t.Status == "Closed"),

            UnreadNotifications = await _context.Notifications
                .CountAsync(n =>
                    n.UserId == agentId && !n.IsRead)
        };
    }

    // EMPLOYEE DASHBOARD
    public async Task<DashboardSummaryResponse> GetEmployeeDashboardAsync(
        int employeeId)
    {
        var tickets = _context.Tickets
            .AsNoTracking()
            .Where(t => t.CreatedBy == employeeId);

        return new DashboardSummaryResponse
        {
            TotalTickets = await tickets.CountAsync(),

            OpenTickets = await tickets.CountAsync(
                t => t.Status == "Open"),

            AssignedTickets = await tickets.CountAsync(
                t => t.Status == "Assigned"),

            InProgressTickets = await tickets.CountAsync(
                t => t.Status == "In Progress"),

            ResolvedTickets = await tickets.CountAsync(
                t => t.Status == "Resolved"),

            ClosedTickets = await tickets.CountAsync(
                t => t.Status == "Closed"),

            UnreadNotifications = await _context.Notifications
                .CountAsync(n =>
                    n.UserId == employeeId && !n.IsRead)
        };
    }
    // TICKET PRIORITY CHART
    public async Task<List<TicketPriorityChartResponse>>
        GetTicketPriorityChartAsync()
    {
        return await _context.Priorities
            .AsNoTracking()
            .OrderBy(p => p.Level)
            .Select(p => new TicketPriorityChartResponse
            {
                PriorityName = p.Name,
                TotalTickets = _context.Tickets.Count(
                    t => t.PriorityId == p.Id)
            })
            .ToListAsync();
    }

    // TICKET CATEGORY CHART
    public async Task<List<TicketCategoryChartResponse>>
        GetTicketCategoryChartAsync()
    {
        return await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .Select(c => new TicketCategoryChartResponse
            {
                CategoryName = c.Name,
                TotalTickets = _context.Tickets.Count(
                    t => t.CategoryId == c.Id)
            })
            .ToListAsync();
    }

    // MONTHLY TICKET CHART
    public async Task<List<MonthlyTicketChartResponse>>
        GetMonthlyTicketChartAsync()
    {
        var monthlyData = await _context.Tickets
            .AsNoTracking()
            .GroupBy(t => new
            {
                t.CreatedAt.Year,
                t.CreatedAt.Month
            })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                TotalTickets = g.Count()
            })
            .OrderBy(x => x.Year)
            .ThenBy(x => x.Month)
            .ToListAsync();

        return monthlyData.Select(x => new MonthlyTicketChartResponse
        {
            Month = $"{x.Year}-{x.Month:D2}",
            TotalTickets = x.TotalTickets
        }).ToList();
    }

    // TICKET STATUS CHART
    public async Task<List<TicketStatusChartResponse>>
        GetTicketStatusChartAsync()
    {
        var statuses = new[]
        {
        "Open",
        "Assigned",
        "In Progress",
        "Resolved",
        "Closed"
    };

        var statusData = await _context.Tickets
            .AsNoTracking()
            .GroupBy(t => t.Status)
            .Select(g => new
            {
                Status = g.Key,
                TotalTickets = g.Count()
            })
            .ToListAsync();

        return statuses.Select(status => new TicketStatusChartResponse
        {
            Status = status,
            TotalTickets = statusData
                .FirstOrDefault(x => x.Status == status)?.TotalTickets ?? 0
        }).ToList();
    }
}