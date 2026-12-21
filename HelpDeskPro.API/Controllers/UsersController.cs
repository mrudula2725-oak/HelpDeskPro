
using HelpDeskPro.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace HelpDeskPro.API.Controllers;

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
	private readonly IUserService _userService;

	public UsersController(IUserService userService)
	{
		_userService = userService;
	}

	[HttpGet]
	public async Task<IActionResult> GetAll()
	{
		var users = await _userService.GetAllAsync();
		return Ok(users);
	}

	[HttpGet("{id:int}")]
	public async Task<IActionResult> GetById(int id)
	{
		if (id <= 0)
			return BadRequest(new { message = "Invalid user ID." });

		var user = await _userService.GetByIdAsync(id);

		if (user == null)
			return NotFound(new { message = "User not found." });

		return Ok(user);
	}
}
