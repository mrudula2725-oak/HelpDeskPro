using System.ComponentModel.DataAnnotations;
namespace HelpDeskPro.API.DTOs;
public class UpdateTicketStatusRequest
{
    [Required]
    [RegularExpression(
        "^(In Progress|Resolved)$",
        ErrorMessage = "Status must be In Progress or Resolved.")]
    public string Status { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? ResolutionNotes { get; set; }
}
