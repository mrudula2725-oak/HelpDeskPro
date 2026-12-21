using System.ComponentModel.DataAnnotations;

namespace HelpDeskPro.API.DTOs;

public class AddTicketCommentRequest()
{
    [Required(ErrorMessage = "Comment is required.")]
    [MinLength(2, ErrorMessage = "Comment must contain at least 2 characters.")]
    [MaxLength(5000, ErrorMessage = "Comment cannot exceed 5000 characters.")]
    public string CommentText { get; set; } = string.Empty;
}