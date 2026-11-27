using DotnetBackend.Api.Common.Responses;
using DotnetBackend.Application.Identity;
using DotnetBackend.Application.Identity.DTOs;
using DotnetBackend.Application.Identity.Models;
using Microsoft.AspNetCore.Mvc;

namespace DotnetBackend.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IdentityService _identityService;

    public AuthController(IdentityService identityService)
    {
        _identityService = identityService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequestDto request)
    {
        var userId = await _identityService.RegisterUserAsync(request);
        return Ok(
            ApiResponse<object>.Ok(
                new { UserId = userId },
                "User registered successfully."
            )
        );


    }

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<LoginResponseDto>>> Login([FromBody] LoginRequestDto request)
    {
        var user = await _identityService.LoginAsync(request);

        if (user is null)
            return Unauthorized(
           ApiResponse<LoginResponseDto>.Fail("Email Or Password is Wrong.")
       );
        return Ok(
            ApiResponse<LoginResponseDto>.Ok(
                user, "Login Succes"
            )
        );

    }
}