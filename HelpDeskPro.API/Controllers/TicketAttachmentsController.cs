
using System.Security.Claims;
using HelpDeskPro.API.Data;
using HelpDeskPro.API.DTOs;
using HelpDeskPro.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskPro.API.Controllers;

[Authorize]
[ApiController]
[Route("api/ticket-attachments")]
public class TicketAttachmentsController : ControllerBase
{
    private readonly AppDbContext _context;

    public TicketAttachmentsController(AppDbContext context)
    {
        _context = context;
    }

    // POST: api/ticket-attachments/{ticketId}/upload
    [HttpPost("{ticketId:int}/upload")]
    [Authorize(Roles = "Admin,Employee,Agent")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadAttachment(
        int ticketId,
        [FromForm] UploadTicketAttachmentRequest request)
    {
        if (ticketId <= 0)
        {
            return BadRequest(new
            {
                message = "Invalid ticket ID."
            });
        }

        if (request.File == null || request.File.Length == 0)
        {
            return BadRequest(new
            {
                message = "Please select a file to upload."
            });
        }

        // Maximum file size: 5 MB
        const long maxFileSize = 5 * 1024 * 1024;

        if (request.File.Length > maxFileSize)
        {
            return BadRequest(new
            {
                message = "File size cannot exceed 5 MB."
            });
        }

        var allowedExtensions = new[]
        {
            ".pdf", ".png", ".jpg", ".jpeg", ".doc",
            ".docx", ".txt", ".xlsx"
        };

        var extension = Path.GetExtension(
            request.File.FileName).ToLowerInvariant();

        if (!allowedExtensions.Contains(extension))
        {
            return BadRequest(new
            {
                message = "This file type is not allowed."
            });
        }

        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized(new
            {
                message = "Invalid user identity in token."
            });
        }

        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t => t.Id == ticketId);

        if (ticket == null)
        {
            return NotFound(new
            {
                message = "Ticket not found."
            });
        }

        // Employees can upload only to their own tickets.
        if (User.IsInRole("Employee") &&
            ticket.CreatedBy != userId)
        {
            return Forbid();
        }

        // Agents can upload only to tickets assigned to them.
        if (User.IsInRole("Agent") &&
            ticket.AssignedTo != userId)
        {
            return Forbid();
        }

        // Admin can upload to any existing ticket.

        var uploadFolder = Path.Combine(
            Directory.GetCurrentDirectory(),
            "Uploads",
            "TicketAttachments");

        Directory.CreateDirectory(uploadFolder);

        var storedFileName = Guid.NewGuid().ToString("N")
            + extension;

        var filePath = Path.Combine(
            uploadFolder,
            storedFileName);

        try
        {
            await using (var stream = new FileStream(
                filePath,
                FileMode.CreateNew))
            {
                await request.File.CopyToAsync(stream);
            }

            var attachment = new TicketAttachment
            {
                TicketId = ticketId,
                UploadedBy = userId,
                FileName = Path.GetFileName(
                    request.File.FileName),
                StoredFileName = storedFileName,
                ContentType = request.File.ContentType,
                FileSize = request.File.Length,
                FilePath = filePath,
                UploadedAt = DateTime.UtcNow
            };

            _context.TicketAttachments.Add(attachment);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "File uploaded successfully.",
                attachment = new TicketAttachmentResponse
                {
                    Id = attachment.Id,
                    TicketId = attachment.TicketId,
                    UploadedBy = attachment.UploadedBy,
                    FileName = attachment.FileName,
                    ContentType = attachment.ContentType,
                    FileSize = attachment.FileSize,
                    UploadedAt = attachment.UploadedAt
                }
            });
        }
        catch
        {
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }

            throw;
        }
    }

    // GET: api/ticket-attachments/{ticketId}
    [HttpGet("{ticketId:int}")]
    [Authorize(Roles = "Admin,Agent,Employee")]
    public async Task<IActionResult> GetAttachments(int ticketId)
    {
        if (ticketId <= 0)
        {
            return BadRequest(new
            {
                message = "Invalid ticket ID."
            });
        }

        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized(new
            {
                message = "Invalid user identity in token."
            });
        }

        var ticket = await _context.Tickets
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == ticketId);

        if (ticket == null)
        {
            return NotFound(new
            {
                message = "Ticket not found."
            });
        }

        if (User.IsInRole("Employee") &&
            ticket.CreatedBy != userId)
        {
            return Forbid();
        }

        if (User.IsInRole("Agent") &&
            ticket.AssignedTo != userId)
        {
            return Forbid();
        }

        var attachments = await _context.TicketAttachments
            .AsNoTracking()
            .Where(a => a.TicketId == ticketId)
            .OrderByDescending(a => a.UploadedAt)
            .Select(a => new TicketAttachmentResponse
            {
                Id = a.Id,
                TicketId = a.TicketId,
                UploadedBy = a.UploadedBy,
                FileName = a.FileName,
                ContentType = a.ContentType,
                FileSize = a.FileSize,
                UploadedAt = a.UploadedAt
            })
            .ToListAsync();

        return Ok(new
        {
            ticketId,
            totalAttachments = attachments.Count,
            attachments
        });
    }

    // GET: api/ticket-attachments/download/{attachmentId}
    [HttpGet("download/{attachmentId:int}")]
    [Authorize(Roles = "Admin,Agent,Employee")]
    public async Task<IActionResult> DownloadAttachment(
        int attachmentId)
    {
        if (attachmentId <= 0)
        {
            return BadRequest(new
            {
                message = "Invalid attachment ID."
            });
        }

        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized(new
            {
                message = "Invalid user identity in token."
            });
        }

        var attachment = await _context.TicketAttachments
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == attachmentId);

        if (attachment == null)
        {
            return NotFound(new
            {
                message = "Attachment not found."
            });
        }

        var ticket = await _context.Tickets
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == attachment.TicketId);

        if (ticket == null)
        {
            return NotFound(new
            {
                message = "Associated ticket not found."
            });
        }

        if (User.IsInRole("Employee") &&
            ticket.CreatedBy != userId)
        {
            return Forbid();
        }

        if (User.IsInRole("Agent") &&
            ticket.AssignedTo != userId)
        {
            return Forbid();
        }

        var uploadFolder = Path.GetFullPath(
            Path.Combine(
                Directory.GetCurrentDirectory(),
                "Uploads",
                "TicketAttachments"));

        var filePath = Path.GetFullPath(attachment.FilePath);

        if (!filePath.StartsWith(
            uploadFolder + Path.DirectorySeparatorChar,
            StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new
            {
                message = "Invalid attachment storage path."
            });
        }

        if (!System.IO.File.Exists(filePath))
        {
            return NotFound(new
            {
                message = "File not found on the server."
            });
        }

        var memory = new MemoryStream();

        await using (var stream = new FileStream(
            filePath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read))
        {
            await stream.CopyToAsync(memory);
        }

        memory.Position = 0;

        return File(
            memory,
            attachment.ContentType,
            attachment.FileName);
    }
}
