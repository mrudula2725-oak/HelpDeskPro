
using System.ComponentModel.DataAnnotations;

namespace HelpDeskPro.API.DTOs;

public class AssignTicketRequest
{
    [Range(1, int.MaxValue)]
    public int AgentId { get; set; }
}
