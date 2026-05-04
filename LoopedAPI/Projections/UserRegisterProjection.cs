using LoopedAPI.Models;
using Microsoft.AspNetCore.StaticAssets;

namespace LoopedAPI.Projections;

public class UserRegisterProjection
{
    public required string Username { get; set; }
    public required string Password { get; set; } = String.Empty;
    public required string Email { get; set; }

    public static UserRegisterProjection FromUser(User u)
    {
        return new UserRegisterProjection
        {
            Username = u.Username,
            Password = u.PasswordHash,
            Email = u.Email,
        };
    }
}