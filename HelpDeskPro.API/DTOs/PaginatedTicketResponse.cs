using HelpDeskPro.API.Models;

namespace HelpDeskPro.API.DTOs;

public class PaginatedTicketResponse
{
    public int TotalRecords { get; set; }

    public int PageNumber { get; set; }

    public int PageSize { get; set; }

    public int TotalPages { get; set; }

    public bool HasPreviousPage { get; set; }

    public bool HasNextPage { get; set; }

    public List<Ticket> Tickets { get; set; } = new();
}