using System.Security.Claims;

namespace ProjectTaskManagement.Application.Abstractions.Identity;

public interface IJwtTokenService
{
    (string Token, DateTime ExpiresAt) GenerateToken(string userId, string email, IEnumerable<string> roles, IEnumerable<Claim>? extraClaims = null);
}
