using CalendarApp.Data;
using CalendarApp.Models;
using CalendarApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace CalendarApp.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<AppUser> _um;
    private readonly TokenService _tokens;

    public AuthController(UserManager<AppUser> um, TokenService tokens)
    {
        _um = um; _tokens = tokens;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<TokenResponse>> Login([FromBody] LoginRequest req)
    {
        var user = await _um.FindByEmailAsync(req.Email);
        if (user == null) return Unauthorized();

        var ok = await _um.CheckPasswordAsync(user, req.Password);
        if (!ok) return Unauthorized();

        var (access, refresh, accessExp) =
            await _tokens.IssueTokensAsync(user, HttpContext.Connection.RemoteIpAddress?.ToString());

        return new TokenResponse(access, refresh.Token, accessExp);
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<ActionResult<TokenResponse>> Refresh([FromBody] RefreshRequest req)
    {
        var res = await _tokens.RefreshAsync(req.RefreshToken, HttpContext.Connection.RemoteIpAddress?.ToString());
        if (res == null) return Unauthorized();

        return new TokenResponse(res.Value.access, res.Value.refresh.Token, res.Value.accessExp);
    }

    [HttpPost("revoke")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> Revoke([FromBody] RefreshRequest req)
    {
        var ok = await _tokens.RevokeAsync(req.RefreshToken, HttpContext.Connection.RemoteIpAddress?.ToString());
        return ok ? Ok() : BadRequest();
    }
}
