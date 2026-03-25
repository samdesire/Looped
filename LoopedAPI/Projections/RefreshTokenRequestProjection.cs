namespace LoopedAPI.Projections;

public class RefreshTokenRequestProjection
{
    public Guid UserId { get; set; }
    public required string RefreshToken { get; set; }
}