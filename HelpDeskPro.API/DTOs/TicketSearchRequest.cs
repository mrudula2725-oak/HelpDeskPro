namespace HelpDeskPro.API.DTOs;

public class TicketSearchRequest
{
    // Search
    public string? Search { get; set; }

    // Filters
    public string? Status { get; set; }
    public int? PriorityId { get; set; }
    public int? CategoryId { get; set; }
    public int? AssignedTo { get; set; }
    public int? CreatedBy { get; set; }

    // Date range
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }

    // Pagination
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;

    // Sorting
    public string SortBy { get; set; } = "CreatedAt";
    public string SortOrder { get; set; } = "desc";
}