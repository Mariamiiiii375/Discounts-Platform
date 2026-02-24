using Discounts.Application.Authentication.DTOs;

namespace Discounts.Application.Authentication;

public interface IAuthenticationService
{
    Task<TokenResponseDto?> LoginAsync(LoginRequestDto dto, CancellationToken cancellationToken = default);
    Task LogoutAsync(CancellationToken cancellationToken = default);
    Task<RegisterResultDto?> RegisterAsync(RegisterRequestDto dto, CancellationToken cancellationToken = default);
}
