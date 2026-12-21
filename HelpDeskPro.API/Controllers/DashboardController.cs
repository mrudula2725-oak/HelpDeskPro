using System.Security.Claims;
using HelpDeskPro.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskPro.API.Controllers;

[Authorize]
[ApiController]
[Route("api/dashboard")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    // GET: api/dashboard/admin
    [HttpGet("admin")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAdminDashboard()
    {
        var result = await _dashboardService.GetAdminDashboardAsync();
        return Ok(result);
    }

    // GET: api/dashboard/agent
    [HttpGet("agent")]
    [Authorize(Roles = "Agent")]
    public async Task<IActionResult> GetAgentDashboard()
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var agentId))
        {
            return Unauthorized(new
            {
                message = "Invalid user identity in token."
            });
        }

        var result = await _dashboardService.GetAgentDashboardAsync(agentId);
        return Ok(result);
    }

    // GET: api/dashboard/employee
    [HttpGet("employee")]
    [Authorize(Roles = "Employee")]
    public async Task<IActionResult> GetEmployeeDashboard()
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var employeeId))
        {
            return Unauthorized(new
            {
                message = "Invalid user identity in token."
            });
        }

        var result = await _dashboardService.GetEmployeeDashboardAsync(employeeId);
        return Ok(result);
    }
    // GET: api/dashboard/charts/priority
    [HttpGet("charts/priority")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetPriorityChart()
    {
        var result = await _dashboardService.GetTicketPriorityChartAsync();
        return Ok(result);
    }

    // GET: api/dashboard/charts/category
    [HttpGet("charts/category")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetCategoryChart()
    {
        var result = await _dashboardService.GetTicketCategoryChartAsync();
        return Ok(result);
    }

    // GET: api/dashboard/charts/monthly
    [HttpGet("charts/monthly")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetMonthlyChart()
    {
        var result = await _dashboardService.GetMonthlyTicketChartAsync();
        return Ok(result);
    }

    // GET: api/dashboard/charts/status
    [HttpGet("charts/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetStatusChart()
    {
        var result = await _dashboardService.GetTicketStatusChartAsync();
        return Ok(result);
    }
}