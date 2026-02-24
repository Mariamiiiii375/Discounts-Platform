using Discounts.Application.Merchants;
using Discounts.Domain.Common.Contracts;
using Discounts.Domain.Common.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Discounts.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MerchantController : ControllerBase
{
    private readonly IMerchantService _merchantService;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly IUnitOfWork _unitOfWork;

    public MerchantController(
        IMerchantService merchantService,
        ICurrentUserContext currentUserContext,
        IUnitOfWork unitOfWork)
    {
        _merchantService = merchantService;
        _currentUserContext = currentUserContext;
        _unitOfWork = unitOfWork;
    }

   
    [HttpGet("dashboard")]
    [Authorize(Roles = nameof(UserRole.Merchant))]
    public async Task<IActionResult> GetDashboard(CancellationToken cancellationToken = default)
    {
        var userId = _currentUserContext.UserId;
        if (userId == null)
            return Unauthorized();

        var dashboard = await _merchantService.GetDashboardAsync(userId.Value, cancellationToken);
        if (dashboard == null)
            return NotFound(new { message = "Merchant profile not found." });

        return Ok(dashboard);
    }

  
    [HttpGet("sales-history")]
    [Authorize(Roles = nameof(UserRole.Merchant))]
    public async Task<IActionResult> GetSalesHistory(CancellationToken cancellationToken = default)
    {
        var userId = _currentUserContext.UserId;
        if (userId == null)
            return Unauthorized();

        var merchant = await _unitOfWork.Merchants.GetByUserIdAsync(userId.Value, cancellationToken);
        if (merchant == null)
            return NotFound(new { message = "Merchant profile not found." });

        var salesHistory = await _merchantService.GetSalesHistoryAsync(merchant.Id, cancellationToken);
        if (salesHistory == null)
            return NotFound(new { message = "Merchant not found." });

        return Ok(salesHistory);
    }
}
