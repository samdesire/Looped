using LoopedAPI.Data;
using LoopedAPI.Models;
using Microsoft.AspNetCore.Mvc;
using LoopedAPI.Services;
using Microsoft.AspNetCore.Authorization;
using LoopedAPI.Projections;


namespace LoopedAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<User>> Register(UserRegisterProjection request)
    {
        var user = await authService.RegisterAsync(request);

        if(user is null)
        {
            return BadRequest("Username already exists.");
        }

        return Ok(user);
    }

    [HttpPost("login")]
    public async Task<ActionResult<TokenResponseProjection>> Login(UserLoginProjection request)
    {
        var result = await authService.LoginAsync(request);

        if(result is null)
        {
            return BadRequest("Invalid username or password.");
        }

        return Ok(result);
    }

    [HttpPost("refresh-token")]
    public async Task<ActionResult<TokenResponseProjection>> RefreshToken(RefreshTokenRequestProjection request)
    {
        var result = await authService.RefreshTokensAsync(request);

        if(result is null || result.AccessToken is null || result.RefreshToken is null)
        {
            return Unauthorized("Invalid refresh token.");
        }

        return Ok(result);
    }

    [Authorize]
    [HttpGet]
    public IActionResult AuthenticatedOnlyEndpoint()
    {
        return Ok("You are authenticated!");
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("admin-only")]
    public IActionResult AdminOnlyEndpoint()
    {
        return Ok("You are an admin!");
    }
}
