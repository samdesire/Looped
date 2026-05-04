using LoopedAPI.Models;
using LoopedAPI.Projections;

namespace LoopedAPI.Services;

public interface IAuthService
{
    Task<User?> RegisterAsync(UserRegisterProjection request);
    Task<TokenResponseProjection?> LoginAsync(UserLoginProjection request);
    Task<TokenResponseProjection?> RefreshTokensAsync(RefreshTokenRequestProjection request);
}
