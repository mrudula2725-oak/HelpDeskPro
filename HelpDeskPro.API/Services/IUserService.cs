
using HelpDeskPro.API.DTOs;

namespace HelpDeskPro.API.Services;

public interface IUserService
{
    Task<List<UserResponse>> GetAllAsync();
    Task<UserResponse?> GetByIdAsync(int id);
}
