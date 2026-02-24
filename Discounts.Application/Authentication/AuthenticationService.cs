using Discounts.Application.Authentication.DTOs;
using Discounts.Domain.Common.Contracts;
using Discounts.Domain.Common.Entities;
using Discounts.Domain.Common.Enums;
using Microsoft.AspNetCore.Identity;

namespace Discounts.Application.Authentication;

public class AuthenticationService : IAuthenticationService
{
    private readonly UserManager<User> _userManager;
    private readonly ITokenService _tokenService;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AuthenticationService(
        UserManager<User> userManager,
        ITokenService tokenService,
        IRefreshTokenRepository refreshTokenRepository,
        IUnitOfWork unitOfWork)
    {
        _userManager = userManager;
        _tokenService = tokenService;
        _refreshTokenRepository = refreshTokenRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<TokenResponseDto?> LoginAsync(LoginRequestDto dto, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
            return null;

        if (user.IsBlocked)
            return null;

        var result = await _userManager.CheckPasswordAsync(user, dto.Password);
        if (!result)
            return null;

        var tokens = await _tokenService.GenerateTokenPairAsync(user, cancellationToken);

        var refreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            Token = tokens.RefreshToken,
            ExpiresOnUtc = DateTime.UtcNow.AddDays(7),
            UserId = user.Id
        };
        await _refreshTokenRepository.AddAsync(refreshToken, cancellationToken);
        await _refreshTokenRepository.SaveAsync(cancellationToken);

        return tokens;
    }

    public Task LogoutAsync(CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    public async Task<RegisterResultDto?> RegisterAsync(RegisterRequestDto dto, CancellationToken cancellationToken = default)
    {
        var existingUser = await _userManager.FindByEmailAsync(dto.Email);
        if (existingUser != null)
            return null;

        var isMerchant = !string.IsNullOrWhiteSpace(dto.CompanyName);
        var role = isMerchant ? nameof(UserRole.Merchant) : nameof(UserRole.Customer);

        var user = new User
        {
            Id = Guid.NewGuid(),
            UserName = dto.Email,
            Email = dto.Email,
            EmailConfirmed = true,
            FirstName = dto.FirstName,
            LastName = dto.LastName ?? string.Empty,
            IsBlocked = false,
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            return null;

        await _userManager.AddToRoleAsync(user, role);

        if (isMerchant)
        {
            var merchant = new Merchant
            {
                Id = Guid.NewGuid(),
                CompanyName = dto.CompanyName!.Trim(),
                Description = dto.CompanyDescription?.Trim(),
                UserId = user.Id,
                IsBlocked = false,
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.Merchants.AddAsync(merchant, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        var tokens = await _tokenService.GenerateTokenPairAsync(user, cancellationToken);

        var refreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            Token = tokens.RefreshToken,
            ExpiresOnUtc = DateTime.UtcNow.AddDays(7),
            UserId = user.Id
        };
        await _refreshTokenRepository.AddAsync(refreshToken, cancellationToken);
        await _refreshTokenRepository.SaveAsync(cancellationToken);

        return new RegisterResultDto
        {
            AccessToken = tokens.AccessToken,
            RefreshToken = tokens.RefreshToken,
            Role = role
        };
    }
}
