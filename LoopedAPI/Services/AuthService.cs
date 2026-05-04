using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LoopedAPI.Data;
using LoopedAPI.Models;
using LoopedAPI.Projections;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace LoopedAPI.Services;

public class AuthService(AppDbContext db, IConfiguration configuration) : IAuthService
{

    public async Task<TokenResponseProjection?> LoginAsync(UserLoginProjection request)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Username == request.Username);
        if (user is null)
        {
            return null;
        }

        if (new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, request.Password)
            == PasswordVerificationResult.Failed)
        {
            return null;
        }

        return await CreateTokenResponse(user);
    }

    private async Task<TokenResponseProjection> CreateTokenResponse(User? user)
    {
        if (user is null)
            throw new ArgumentNullException(nameof(user));

        return new TokenResponseProjection
        {
            AccessToken = CreateToken(user),
            RefreshToken = await GenerateAndSaveRefreshTokenAsync(user)
        };
    }

    public async Task<User?> RegisterAsync(UserRegisterProjection request)
    {
        if (await db.Users.AnyAsync(u => u.Username.ToLower() == request.Username.ToLower()))
        {
            return null;
        }

        var user = new User
        {
            Username = request.Username,
            Email = request.Email,
            PasswordHash = string.Empty,
            Tag = request.Username,
        };

        user.PasswordHash = new PasswordHasher<User>()
            .HashPassword(user, request.Password);

        user.Roles.Add("User");

        db.Users.Add(user);
        await db.SaveChangesAsync();

        return user;
    }

    public async Task<TokenResponseProjection?> RefreshTokensAsync(RefreshTokenRequestProjection request)
    {
        var user = await ValidateRefreshTokenAsync(request.RefreshToken);
        if (user is null)
        {
            return null;
        }

        return await CreateTokenResponse(user);
    }

    private async Task<User?> ValidateRefreshTokenAsync(string refreshToken)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(configuration.GetValue<string>("AppSettings:Token")!));

        ClaimsPrincipal principal;
        try
        {
            principal = tokenHandler.ValidateToken(refreshToken, new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = configuration.GetValue<string>("AppSettings:Issuer"),
                ValidateAudience = true,
                ValidAudience = configuration.GetValue<string>("AppSettings:Audience"),
                ValidateLifetime = true,
                IssuerSigningKey = key,
                ValidateIssuerSigningKey = true
            }, out _);
        }
        catch
        {
            return null;
        }

        var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userId, out var parsedId))
            return null;

        var user = await db.Users.FindAsync(parsedId);
        if (user is null || user.RefreshToken != refreshToken)
            return null;

        return user;
    }

    public async Task<string> GenerateAndSaveRefreshTokenAsync(User user)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        };

        if(user.Roles.Any())
        {
            foreach (var role in user.Roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
        } else
        {
            claims.Add(new Claim(ClaimTypes.Role, "User"));
        }

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(configuration.GetValue<string>("AppSettings:Token")!));

        var cred = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

        var refreshTokenDescriptor = new JwtSecurityToken(
            issuer: configuration.GetValue<string>("AppSettings:Issuer"),
            audience: configuration.GetValue<string>("AppSettings:Audience"),
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: cred
        );

        var refreshToken = new JwtSecurityTokenHandler().WriteToken(refreshTokenDescriptor);
        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        await db.SaveChangesAsync();
        return refreshToken;
    }

    private string CreateToken(User user)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        };

        if(user.Roles.Count != 0)
        {
            foreach (var role in user.Roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
        } else
        {
            claims.Add(new Claim(ClaimTypes.Role, "User"));
        }

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(configuration.GetValue<string>("AppSettings:Token")!));

        var cred = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

        var tokenDescriptor = new JwtSecurityToken(
            issuer: configuration.GetValue<string>("AppSettings:Issuer"),
            audience: configuration.GetValue<string>("AppSettings:Audience"),
            claims: claims,
            expires: DateTime.UtcNow.AddDays(1),
            signingCredentials: cred
        );

        return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
    }
}