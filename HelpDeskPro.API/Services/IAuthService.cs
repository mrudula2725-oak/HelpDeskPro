
using HelpDeskPro.API.DTOs;

namespace HelpDeskPro.API.Services;

public interface IAuthService
{
    Task<UserResponse> RegisterAsync(RegisterRequest request);
    Task<LoginResponse?> LoginAsync(LoginRequest request);
}
