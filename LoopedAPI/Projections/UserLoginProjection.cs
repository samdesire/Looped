using LoopedAPI.Models;
using Microsoft.AspNetCore.StaticAssets;

namespace LoopedAPI.Projections;

public class UserLoginProjection
{
    public required string Username { get; set; }
    public required string Password { get; set; }

    public static UserLoginProjection FromUser(User u)
    {
        return new UserLoginProjection
        {
            Username = u.Username,
            Password = u.PasswordHash
        };
    } 
}