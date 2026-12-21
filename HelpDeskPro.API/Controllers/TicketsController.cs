
using System.Security.Claims;
using System.Text;
using HelpDeskPro.API.Data;
using HelpDeskPro.API.DTOs;
using HelpDeskPro.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskPro.API.Controllers;

[Authorize]
[ApiController]
[Route("api/tickets")]
public class TicketsController : ControllerBase
{
    private readonly AppDbContext _context;

    public TicketsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/tickets
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
            return Unauthorized(new { message = "Invalid user identity in token." });

        var query = _context.Tickets.AsNoTracking().AsQueryable();

        if (User.IsInRole("Admin"))
        {
        }
        else if (User.IsInRole("Agent"))
        {
            query = query.Where(t => t.AssignedTo == userId);
        }
        else if (User.IsInRole("Employee"))
        {
            query = query.Where(t => t.CreatedBy == userId);
        }
        else
        {
            return Forbid();
        }

        var tickets = await query.OrderByDescending(t => t.CreatedAt).ToListAsync();

        return Ok(tickets);
    }

    // GET: api/tickets/search
    [HttpGet("search")]
    public async Task<IActionResult> SearchTickets([FromQuery] TicketSearchRequest request)
    {
        if (request.PageNumber < 1)
            return BadRequest(new { message = "Page number must be at least 1." });

        if (request.PageSize < 1 || request.PageSize > 100)
            return BadRequest(new { message = "Page size must be between 1 and 100." });

        if ((request.PriorityId.HasValue && request.PriorityId.Value <= 0) ||
            (request.CategoryId.HasValue && request.CategoryId.Value <= 0) ||
            (request.AssignedTo.HasValue && request.AssignedTo.Value <= 0) ||
            (request.CreatedBy.HasValue && request.CreatedBy.Value <= 0))
        {
            return BadRequest(new { message = "Filter IDs must be greater than zero." });
        }

        if (request.FromDate.HasValue && request.ToDate.HasValue &&
            request.FromDate.Value.Date > request.ToDate.Value.Date)
        {
            return BadRequest(new { message = "FromDate cannot be later than ToDate." });
        }

        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
            return Unauthorized(new { message = "Invalid user identity in token." });

        var query = _context.Tickets.AsNoTracking().AsQueryable();

        if (User.IsInRole("Admin"))
        {
        }
        else if (User.IsInRole("Agent"))
        {
            query = query.Where(t => t.AssignedTo == userId);
        }
        else if (User.IsInRole("Employee"))
        {
            query = query.Where(t => t.CreatedBy == userId);
        }
        else
        {
            return Forbid();
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var searchText = request.Search.Trim();
            query = query.Where(t =>
                t.Title.Contains(searchText) ||
                t.Description.Contains(searchText));
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = request.Status.Trim();
            query = query.Where(t => t.Status == status);
        }

        if (request.PriorityId.HasValue)
            query = query.Where(t => t.PriorityId == request.PriorityId.Value);

        if (request.CategoryId.HasValue)
            query = query.Where(t => t.CategoryId == request.CategoryId.Value);

        if (request.AssignedTo.HasValue)
            query = query.Where(t => t.AssignedTo == request.AssignedTo.Value);

        if (request.CreatedBy.HasValue)
            query = query.Where(t => t.CreatedBy == request.CreatedBy.Value);

        if (request.FromDate.HasValue)
        {
            var fromDate = request.FromDate.Value.Date;
            query = query.Where(t => t.CreatedAt >= fromDate);
        }

        if (request.ToDate.HasValue)
        {
            var toDate = request.ToDate.Value.Date.AddDays(1);
            query = query.Where(t => t.CreatedAt < toDate);
        }

        var totalRecords = await query.CountAsync();

        var sortBy = request.SortBy?.Trim().ToLowerInvariant();
        var sortOrder = request.SortOrder?.Trim().ToLowerInvariant();

        query = sortBy switch
        {
            "title" => sortOrder == "asc"
                ? query.OrderBy(t => t.Title)
                : query.OrderByDescending(t => t.Title),

            "status" => sortOrder == "asc"
                ? query.OrderBy(t => t.Status)
                : query.OrderByDescending(t => t.Status),

            "priorityid" => sortOrder == "asc"
                ? query.OrderBy(t => t.PriorityId)
                : query.OrderByDescending(t => t.PriorityId),

            "categoryid" => sortOrder == "asc"
                ? query.OrderBy(t => t.CategoryId)
                : query.OrderByDescending(t => t.CategoryId),

            "updatedat" => sortOrder == "asc"
                ? query.OrderBy(t => t.UpdatedAt)
                : query.OrderByDescending(t => t.UpdatedAt),

            _ => sortOrder == "asc"
                ? query.OrderBy(t => t.CreatedAt)
                : query.OrderByDescending(t => t.CreatedAt)
        };

        var tickets = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        var totalPages = (int)Math.Ceiling(totalRecords / (double)request.PageSize);

        return Ok(new PaginatedTicketResponse
        {
            TotalRecords = totalRecords,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalPages = totalPages,
            HasPreviousPage = request.PageNumber > 1,
            HasNextPage = request.PageNumber < totalPages,
            Tickets = tickets
        });
    }

    // GET: api/tickets/export/csv
    [HttpGet("export/csv")]
    public async Task<IActionResult> ExportTicketsCsv([FromQuery] TicketSearchRequest request)
    {
        if ((request.PriorityId.HasValue && request.PriorityId.Value <= 0) ||
            (request.CategoryId.HasValue && request.CategoryId.Value <= 0) ||
            (request.AssignedTo.HasValue && request.AssignedTo.Value <= 0) ||
            (request.CreatedBy.HasValue && request.CreatedBy.Value <= 0))
        {
            return BadRequest(new { message = "Filter IDs must be greater than zero." });
        }

        if (request.FromDate.HasValue && request.ToDate.HasValue &&
            request.FromDate.Value.Date > request.ToDate.Value.Date)
        {
            return BadRequest(new { message = "FromDate cannot be later than ToDate." });
        }

        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
            return Unauthorized(new { message = "Invalid user identity in token." });

        var query = _context.Tickets.AsNoTracking().AsQueryable();

        if (User.IsInRole("Admin"))
        {
        }
        else if (User.IsInRole("Agent"))
        {
            query = query.Where(t => t.AssignedTo == userId);
        }
        else if (User.IsInRole("Employee"))
        {
            query = query.Where(t => t.CreatedBy == userId);
        }
        else
        {
            return Forbid();
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var searchText = request.Search.Trim();
            query = query.Where(t =>
                t.Title.Contains(searchText) ||
                t.Description.Contains(searchText));
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = request.Status.Trim();
            query = query.Where(t => t.Status == status);
        }

        if (request.PriorityId.HasValue)
            query = query.Where(t => t.PriorityId == request.PriorityId.Value);

        if (request.CategoryId.HasValue)
            query = query.Where(t => t.CategoryId == request.CategoryId.Value);

        if (request.AssignedTo.HasValue)
            query = query.Where(t => t.AssignedTo == request.AssignedTo.Value);

        if (request.CreatedBy.HasValue)
            query = query.Where(t => t.CreatedBy == request.CreatedBy.Value);

        if (request.FromDate.HasValue)
        {
            var fromDate = request.FromDate.Value.Date;
            query = query.Where(t => t.CreatedAt >= fromDate);
        }

        if (request.ToDate.HasValue)
        {
            var toDate = request.ToDate.Value.Date.AddDays(1);
            query = query.Where(t => t.CreatedAt < toDate);
        }

        var sortBy = request.SortBy?.Trim().ToLowerInvariant();
        var sortOrder = request.SortOrder?.Trim().ToLowerInvariant();

        query = sortBy switch
        {
            "title" => sortOrder == "asc"
                ? query.OrderBy(t => t.Title)
                : query.OrderByDescending(t => t.Title),

            "status" => sortOrder == "asc"
                ? query.OrderBy(t => t.Status)
                : query.OrderByDescending(t => t.Status),

            "priorityid" => sortOrder == "asc"
                ? query.OrderBy(t => t.PriorityId)
                : query.OrderByDescending(t => t.PriorityId),

            "categoryid" => sortOrder == "asc"
                ? query.OrderBy(t => t.CategoryId)
                : query.OrderByDescending(t => t.CategoryId),

            "updatedat" => sortOrder == "asc"
                ? query.OrderBy(t => t.UpdatedAt)
                : query.OrderByDescending(t => t.UpdatedAt),

            _ => sortOrder == "asc"
                ? query.OrderBy(t => t.CreatedAt)
                : query.OrderByDescending(t => t.CreatedAt)
        };

        var tickets = await query.ToListAsync();

        var userIds = tickets
            .SelectMany(t => t.AssignedTo.HasValue
                ? new[] { t.CreatedBy, t.AssignedTo.Value }
                : new[] { t.CreatedBy })
            .Distinct()
            .ToList();

        var categoryIds = tickets.Select(t => t.CategoryId).Distinct().ToList();
        var priorityIds = tickets.Select(t => t.PriorityId).Distinct().ToList();

        var users = await _context.Users
            .AsNoTracking()
            .Where(u => userIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.Username);

        var categories = await _context.Categories
            .AsNoTracking()
            .Where(c => categoryIds.Contains(c.Id))
            .ToDictionaryAsync(c => c.Id, c => c.Name);

        var priorities = await _context.Priorities
            .AsNoTracking()
            .Where(p => priorityIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, p => p.Name);

        var csv = new StringBuilder();

        csv.AppendLine("Ticket ID,Title,Description,Created By,Assigned To,Category,Priority,Status,Resolution Notes,Created At,Updated At,Assigned At,Resolved At,Closed At");

        foreach (var ticket in tickets)
        {
            var createdByName = users.TryGetValue(ticket.CreatedBy, out var creatorName)
                ? creatorName : "Unknown User";

            var assignedToName = ticket.AssignedTo.HasValue &&
                users.TryGetValue(ticket.AssignedTo.Value, out var agentName)
                    ? agentName : "";

            var categoryName = categories.TryGetValue(ticket.CategoryId, out var catName)
                ? catName : "Unknown Category";

            var priorityName = priorities.TryGetValue(ticket.PriorityId, out var priorityNameValue)
                ? priorityNameValue : "Unknown Priority";

            var values = new string[]
            {
                ticket.Id.ToString(),
                ticket.Title,
                ticket.Description,
                createdByName,
                assignedToName,
                categoryName,
                priorityName,
                ticket.Status,
                ticket.ResolutionNotes ?? "",
                ticket.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"),
                ticket.UpdatedAt.ToString("yyyy-MM-dd HH:mm:ss"),
                ticket.AssignedAt?.ToString("yyyy-MM-dd HH:mm:ss") ?? "",
                ticket.ResolvedAt?.ToString("yyyy-MM-dd HH:mm:ss") ?? "",
                ticket.ClosedAt?.ToString("yyyy-MM-dd HH:mm:ss") ?? ""
            };

            csv.AppendLine(string.Join(",", values.Select(EscapeCsvValue)));
        }

        var fileBytes = Encoding.UTF8.GetPreamble()
            .Concat(Encoding.UTF8.GetBytes(csv.ToString()))
            .ToArray();

        var fileName = $"HelpDeskPro_Tickets_{DateTime.UtcNow:yyyyMMdd_HHmmss}.csv";

        return File(fileBytes, "text/csv; charset=utf-8", fileName);
    }

    private static string EscapeCsvValue(string value)
    {
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }

    // GET: api/tickets/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        if (id <= 0)
            return BadRequest(new { message = "Invalid ticket ID." });

        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
            return Unauthorized(new { message = "Invalid user identity in token." });

        var query = _context.Tickets.AsNoTracking().Where(t => t.Id == id);

        if (User.IsInRole("Admin"))
        {
        }
        else if (User.IsInRole("Agent"))
        {
            query = query.Where(t => t.AssignedTo == userId);
        }
        else if (User.IsInRole("Employee"))
        {
            query = query.Where(t => t.CreatedBy == userId);
        }
        else
        {
            return Forbid();
        }

        var ticket = await query.FirstOrDefaultAsync();

        if (ticket == null)
            return NotFound(new { message = "Ticket not found." });

        return Ok(ticket);
    }

    // POST: api/tickets
    [HttpPost]
    [Authorize(Roles = "Employee")]
    public async Task<IActionResult> Create([FromBody] CreateTicketRequest request)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
            return Unauthorized(new { message = "Invalid user identity in token." });

        var categoryExists = await _context.Categories.AnyAsync(c => c.Id == request.CategoryId);

        if (!categoryExists)
            return BadRequest(new { message = "Invalid category ID." });

        var priorityExists = await _context.Priorities.AnyAsync(p => p.Id == request.PriorityId);

        if (!priorityExists)
            return BadRequest(new { message = "Invalid priority ID." });

        var ticket = new Ticket
        {
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            CreatedBy = userId,
            CategoryId = request.CategoryId,
            PriorityId = request.PriorityId,
            Status = "Open"
        };

        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();

        var notification = new Notification
        {
            UserId = userId,
            TicketId = ticket.Id,
            Title = "Ticket Created",
            Message = $"Your ticket '{ticket.Title}' has been submitted successfully.",
            Type = "Success",
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };

        _context.Notifications.Add(notification);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = ticket.Id },
            new { message = "Ticket created successfully.", ticket });
    }

    // PUT: api/tickets/{id}/assign
    [HttpPut("{id:int}/assign")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AssignTicket(int id, [FromBody] AssignTicketRequest request)
    {
        if (id <= 0)
            return BadRequest(new { message = "Invalid ticket ID." });

        var ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == id);

        if (ticket == null)
            return NotFound(new { message = "Ticket not found." });

        var agentExists = await _context.Users.AnyAsync(u =>
            u.Id == request.AgentId &&
            u.Role != null &&
            u.Role.Name == "Agent");

        if (!agentExists)
            return BadRequest(new { message = "Invalid Agent ID. Please select a valid Agent." });

        var adminIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(adminIdValue, out var adminId))
            return Unauthorized(new { message = "Invalid user identity in token." });

        var oldStatus = ticket.Status;
        var changeTime = DateTime.UtcNow;

        ticket.AssignedTo = request.AgentId;
        ticket.AssignedAt = changeTime;
        ticket.Status = "Assigned";
        ticket.UpdatedAt = changeTime;

        var history = new TicketStatusHistory
        {
            TicketId = ticket.Id,
            ChangedBy = adminId,
            OldStatus = oldStatus,
            NewStatus = "Assigned",
            ChangeNote = "Ticket assigned to Agent ID " + request.AgentId,
            ChangedAt = changeTime
        };

        _context.TicketStatusHistories.Add(history);

        var agentNotification = new Notification
        {
            UserId = request.AgentId,
            TicketId = ticket.Id,
            Title = "New Ticket Assigned",
            Message = $"Ticket '{ticket.Title}' has been assigned to you.",
            Type = "Info",
            IsRead = false,
            CreatedAt = changeTime
        };

        var employeeNotification = new Notification
        {
            UserId = ticket.CreatedBy,
            TicketId = ticket.Id,
            Title = "Ticket Assigned",
            Message = $"Your ticket '{ticket.Title}' has been assigned to an agent.",
            Type = "Info",
            IsRead = false,
            CreatedAt = changeTime
        };

        _context.Notifications.Add(agentNotification);
        _context.Notifications.Add(employeeNotification);

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Ticket assigned successfully. Notifications sent to Agent and Employee.",
            ticket
        });
    }

    // PUT: api/tickets/{id}/status
    [HttpPut("{id:int}/status")]
    [Authorize(Roles = "Agent")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateTicketStatusRequest request)
    {
        if (id <= 0)
            return BadRequest(new { message = "Invalid ticket ID." });

        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var agentId))
            return Unauthorized(new { message = "Invalid user identity in token." });

        var ticket = await _context.Tickets.FirstOrDefaultAsync(t =>
            t.Id == id && t.AssignedTo == agentId);

        if (ticket == null)
            return NotFound(new { message = "Ticket not found or not assigned to you." });

        var newStatus = request.Status.Trim();

        if (ticket.Status == "Assigned" && newStatus != "In Progress")
            return BadRequest(new { message = "Assigned tickets can only move to In Progress." });

        if (ticket.Status == "In Progress" && newStatus != "Resolved")
            return BadRequest(new { message = "In Progress tickets can only move to Resolved." });

        if (ticket.Status != "Assigned" && ticket.Status != "In Progress")
            return BadRequest(new { message = "This ticket cannot be updated from its current status." });

        if (newStatus == "Resolved" && string.IsNullOrWhiteSpace(request.ResolutionNotes))
            return BadRequest(new { message = "Resolution notes are required when resolving a ticket." });

        var oldStatus = ticket.Status;
        var changeTime = DateTime.UtcNow;

        ticket.Status = newStatus;
        ticket.UpdatedAt = changeTime;

        if (newStatus == "Resolved")
        {
            ticket.ResolutionNotes = request.ResolutionNotes!.Trim();
            ticket.ResolvedAt = changeTime;
        }

        var history = new TicketStatusHistory
        {
            TicketId = ticket.Id,
            ChangedBy = agentId,
            OldStatus = oldStatus,
            NewStatus = newStatus,
            ChangeNote = newStatus == "Resolved"
                ? "Agent resolved the ticket."
                : "Agent started working on the ticket.",
            ChangedAt = changeTime
        };

        _context.TicketStatusHistories.Add(history);

        var employeeNotification = new Notification
        {
            UserId = ticket.CreatedBy,
            TicketId = ticket.Id,
            Title = "Ticket Status Updated",
            Message = newStatus == "Resolved"
                ? $"Your ticket '{ticket.Title}' has been resolved."
                : $"Work has started on your ticket '{ticket.Title}'.",
            Type = newStatus == "Resolved" ? "Success" : "Info",
            IsRead = false,
            CreatedAt = changeTime
        };

        _context.Notifications.Add(employeeNotification);

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Ticket status updated successfully. Employee notification sent.",
            ticket
        });
    }

    // PUT: api/tickets/{id}/close
    [HttpPut("{id:int}/close")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CloseTicket(int id)
    {
        if (id <= 0)
            return BadRequest(new { message = "Invalid ticket ID." });

        var ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == id);

        if (ticket == null)
            return NotFound(new { message = "Ticket not found." });

        if (ticket.Status != "Resolved")
            return BadRequest(new { message = "Only resolved tickets can be closed." });

        var adminIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(adminIdValue, out var adminId))
            return Unauthorized(new { message = "Invalid user identity in token." });

        var oldStatus = ticket.Status;
        var changeTime = DateTime.UtcNow;

        ticket.Status = "Closed";
        ticket.ClosedAt = changeTime;
        ticket.UpdatedAt = changeTime;

        var history = new TicketStatusHistory
        {
            TicketId = ticket.Id,
            ChangedBy = adminId,
            OldStatus = oldStatus,
            NewStatus = "Closed",
            ChangeNote = "Ticket closed by Admin.",
            ChangedAt = changeTime
        };

        _context.TicketStatusHistories.Add(history);

        // Automatically notify the Employee when Admin closes the ticket.
        var employeeNotification = new Notification
        {
            UserId = ticket.CreatedBy,
            TicketId = ticket.Id,
            Title = "Ticket Closed",
            Message = $"Your ticket '{ticket.Title}' has been closed.",
            Type = "Success",
            IsRead = false,
            CreatedAt = changeTime
        };

        _context.Notifications.Add(employeeNotification);

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Ticket closed successfully. Employee notification sent.",
            ticket
        });
    }

    // GET: api/tickets/{id}/comments
    [HttpGet("{id:int}/comments")]
    [Authorize(Roles = "Admin,Agent,Employee")]
    public async Task<IActionResult> GetComments(int id)
    {
        if (id <= 0)
            return BadRequest(new { message = "Invalid ticket ID." });

        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
            return Unauthorized(new { message = "Invalid user identity in token." });

        var ticket = await _context.Tickets.AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id);

        if (ticket == null)
            return NotFound(new { message = "Ticket not found." });

        if (User.IsInRole("Employee") && ticket.CreatedBy != userId)
            return Forbid();

        if (User.IsInRole("Agent") && ticket.AssignedTo != userId)
            return Forbid();

        var comments = await _context.TicketComments.AsNoTracking()
            .Where(c => c.TicketId == id)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync();

        return Ok(new
        {
            ticketId = id,
            totalComments = comments.Count,
            comments
        });
    }

    // POST: api/tickets/{id}/comments
    [HttpPost("{id:int}/comments")]
    [Authorize(Roles = "Admin,Agent,Employee")]
    public async Task<IActionResult> AddComment(
        int id,
        [FromBody] CreateTicketCommentRequest request)
    {
        if (id <= 0)
            return BadRequest(new { message = "Invalid ticket ID." });

        if (request == null || string.IsNullOrWhiteSpace(request.CommentText))
            return BadRequest(new { message = "Comment cannot be empty." });

        var commentText = request.CommentText.Trim();

        if (commentText.Length > 2000)
            return BadRequest(new { message = "Comment cannot exceed 2000 characters." });

        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
            return Unauthorized(new { message = "Invalid user identity in token." });

        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t => t.Id == id);

        if (ticket == null)
            return NotFound(new { message = "Ticket not found." });

        // Employee can comment only on their own tickets.
        if (User.IsInRole("Employee") && ticket.CreatedBy != userId)
            return Forbid();

        // Agent can comment only on assigned tickets.
        if (User.IsInRole("Agent") && ticket.AssignedTo != userId)
            return Forbid();

        var comment = new TicketComment
        {
            TicketId = id,
            UserId = userId,
            CommentText = commentText,
            CreatedAt = DateTime.UtcNow
        };

        _context.TicketComments.Add(comment);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Comment added successfully.",
            comment
        });
    }

    // GET: api/tickets/{id}/history
    [HttpGet("{id}/history")]
    [Authorize(Roles = "Admin,Agent,Employee")]
    public async Task<IActionResult> GetTicketHistory(int id)
    {
        if (id <= 0)
            return BadRequest(new { message = "Invalid ticket ID." });

        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
            return Unauthorized(new { message = "Invalid user identity in token." });

        var ticket = await _context.Tickets.AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id);

        if (ticket == null)
            return NotFound(new { message = "Ticket not found." });

        if (User.IsInRole("Employee") && ticket.CreatedBy != userId)
            return Forbid();

        if (User.IsInRole("Agent") && ticket.AssignedTo != userId)
            return Forbid();

        var history = await _context.TicketStatusHistories.AsNoTracking()
            .Where(h => h.TicketId == id)
            .OrderBy(h => h.ChangedAt)
            .ToListAsync();

        return Ok(new
        {
            ticketId = id,
            totalChanges = history.Count,
            history
        });
    }
}
