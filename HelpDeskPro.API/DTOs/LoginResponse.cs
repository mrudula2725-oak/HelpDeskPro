namespace HelpDeskPro.API.DTOs;

public class LoginResponse
{
    public string Message { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public UserResponse User { get; set; } = new();
}