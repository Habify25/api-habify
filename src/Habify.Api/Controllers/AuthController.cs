using Habify.Api.Dtos.Auth;
using Habify.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Habify.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterRequestDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var result = await _authService.RegisterAsync(dto);
        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginRequestDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var result = await _authService.LoginAsync(dto);
        return Ok(result);
    }
}
