using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using CalendarApp.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace CalendarApp.Services;

public class TokenService
{
    private readonly IConfiguration _cfg;
    private readonly UserManager<AppUser> _um;
    private readonly AppDbContext _db;

    public TokenService(IConfiguration cfg, UserManager<AppUser> um, AppDbContext db)
    {
        _cfg = cfg; _um = um; _db = db;
    }

    // >>> access token, refresh token ve access'in gerçek bitiş zamanı birlikte dönüyor
    public async Task<(string accessToken, RefreshToken refresh, DateTime accessExpiresUtc)> IssueTokensAsync(AppUser user, string? ip)
    {
        var jwt = _cfg.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.UniqueName, user.UserName ?? user.Email ?? user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email ?? ""),
            new(ClaimTypes.NameIdentifier, user.Id) // ek
        };

        // ROL claim'leri ekle
        var roles = await _um.GetRolesAsync(user);
        foreach (var r in roles)
            claims.Add(new Claim(ClaimTypes.Role, r));

        var accessExpiresUtc = DateTime.UtcNow.AddMinutes(double.Parse(jwt["AccessTokenMinutes"]!));

        var token = new JwtSecurityToken(
            issuer: jwt["Issuer"],
            audience: jwt["Audience"],
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: accessExpiresUtc,
            signingCredentials: creds);

        var access = new JwtSecurityTokenHandler().WriteToken(token);

        var refresh = new RefreshToken
        {
            Token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)),
            UserId = user.Id,
            Expires = DateTime.UtcNow.AddDays(double.Parse(jwt["RefreshTokenDays"]!)),
            Created = DateTime.UtcNow,             // ek
            CreatedByIp = ip
        };
        _db.RefreshTokens.Add(refresh);
        await _db.SaveChangesAsync();

        return (access, refresh, accessExpiresUtc);
    }

    // >>> aynı tuple tipinde döndürüyoruz
    public async Task<(string access, RefreshToken refresh, DateTime accessExp)?> RefreshAsync(string refreshToken, string? ip)
    {
        var token = await _db.RefreshTokens
            .Include(x => x.User)
            .SingleOrDefaultAsync(x => x.Token == refreshToken);

        if (token == null || !token.IsActive) return null;

        token.Revoked = DateTime.UtcNow;
        token.RevokedByIp = ip;

        var res = await IssueTokensAsync(token.User, ip);
        token.ReplacedByToken = res.refresh.Token;

        await _db.SaveChangesAsync();
        return res;
    }

    public async Task<bool> RevokeAsync(string refreshToken, string? ip)
    {
        var token = await _db.RefreshTokens.SingleOrDefaultAsync(x => x.Token == refreshToken);
        if (token == null || !token.IsActive) return false;

        token.Revoked = DateTime.UtcNow;
        token.RevokedByIp = ip;
        await _db.SaveChangesAsync();
        return true;
    }
}
