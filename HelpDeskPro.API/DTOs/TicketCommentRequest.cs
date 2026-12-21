
using System.ComponentModel.DataAnnotations;

namespace HelpDeskPro.API.DTOs;

public class CreateTicketCommentRequest
{
    [Required]
    [StringLength(2000, MinimumLength = 1)]
    public string CommentText { get; set; } = string.Empty;
}
