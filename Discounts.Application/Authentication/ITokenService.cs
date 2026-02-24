using Discounts.Application.Authentication.DTOs;
using Discounts.Domain.Common.Entities;
using System.Security.Claims;

namespace Discounts.Application.Authentication;

public interface ITokenService
{
    Task<TokenResponseDto> GenerateTokenPairAsync(User user, CancellationToken cancellationToken = default);
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
    
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
}
