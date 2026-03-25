namespace LoopedAPI.Projections;

public class TokenResponseProjection
{
    public required string AccessToken { get; set; }
    public required string RefreshToken { get; set; }
}