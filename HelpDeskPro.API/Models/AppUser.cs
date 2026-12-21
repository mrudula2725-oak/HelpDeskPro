using Microsoft.AspNetCore.Identity;

namespace HelpDeskPro.API.Models;

public class AppUser
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int RoleId { get; set; }
    public Role? Role { get; set; } = null;
}