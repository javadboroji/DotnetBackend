using DotnetBackend.Domain.Entities;

namespace DotnetBackend.Application.Identity.Interfaces;

public interface IJwtTokenService
{
    JwtTokenResult GenerateToken(User user);
}

public record JwtTokenResult(string AccessToken, DateTime ExpiresAt);