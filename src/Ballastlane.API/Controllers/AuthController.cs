using Ballastlane.Application.DTOs.Users;
using Ballastlane.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Ballastlane.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;

    public AuthController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<UserResponse>> Register([FromBody] CreateUserRequest request)
    {
        var user = await _userService.RegisterAsync(request);
        return CreatedAtAction(nameof(Register), user);
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
    {
        var response = await _userService.LoginAsync(request);
        return Ok(response);
    }
}
