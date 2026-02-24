using Discounts.Application.Purchases;
using Discounts.Application.Purchases.DTOs;
using Discounts.Domain.Common.Contracts;
using Discounts.Domain.Common.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Discounts.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PurchasesController : ControllerBase
{
    private readonly IPurchaseService _purchaseService;
    private readonly ICurrentUserContext _currentUserContext;

    public PurchasesController(
        IPurchaseService purchaseService,
        ICurrentUserContext currentUserContext)
    {
        _purchaseService = purchaseService;
        _currentUserContext = currentUserContext;
    }


    [Authorize(Roles = nameof(UserRole.Customer))]
    [HttpPost]
   
    public async Task<IActionResult> Purchase([FromBody] CreatePurchaseDto dto, CancellationToken cancellationToken = default)
    {
        var userId = _currentUserContext.UserId;
        if (userId == null)
            return Unauthorized();

        var coupon = await _purchaseService.PurchaseAsync(userId.Value, dto.DiscountId, cancellationToken);
        if (coupon == null)
            return BadRequest(new { message = "Discount not found, not approved, or no coupons left." });

        return Ok(coupon);
    }


    [HttpGet("my-coupons")]
    [Authorize(Roles = nameof(UserRole.Customer))]
    public async Task<IActionResult> GetMyCoupons(CancellationToken cancellationToken = default)
    {
        var userId = _currentUserContext.UserId;
        if (userId == null)
            return Unauthorized();

        var coupons = await _purchaseService.GetByUserIdAsync(userId.Value, cancellationToken);
        return Ok(coupons);
    }
}
