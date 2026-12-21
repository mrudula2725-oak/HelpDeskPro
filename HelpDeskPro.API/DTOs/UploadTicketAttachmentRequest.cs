using Microsoft.AspNetCore.Http;
namespace HelpDeskPro.API.DTOs;

public class UploadTicketAttachmentRequest
{
    public IFormFile? File { get; set; }
}
