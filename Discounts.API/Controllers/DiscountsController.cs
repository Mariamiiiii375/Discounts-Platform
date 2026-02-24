using Discounts.Application.Discounts;
using Discounts.Application.Discounts.DTOs;
using Discounts.Domain.Common.Contracts;
using Discounts.Domain.Common.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Discounts.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DiscountsController : ControllerBase
{
    private readonly IDiscountService _discountService;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly IUnitOfWork _unitOfWork;

    public DiscountsController(
        IDiscountService discountService,
        ICurrentUserContext currentUserContext,
        IUnitOfWork unitOfWork)
    {
        _discountService = discountService;
        _currentUserContext = currentUserContext;
        _unitOfWork = unitOfWork;
    }

   
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetApproved(
        [FromQuery] Guid? categoryId = null,
        [FromQuery] decimal? minPrice = null,
        [FromQuery] decimal? maxPrice = null,
        CancellationToken cancellationToken = default)
    {
        var discounts = await _discountService.GetApprovedAsync(categoryId, minPrice, maxPrice, cancellationToken);
        return Ok(discounts);
    }

  
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken = default)
    {
        var discount = await _discountService.GetDetailsAsync(id, cancellationToken);
        if (discount == null)
            return NotFound(new { message = "Discount not found." });

        return Ok(discount);
    }

    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Merchant))]
    public async Task<IActionResult> Create([FromBody] CreateDiscountDto dto, CancellationToken cancellationToken = default)
    {
        var userId = _currentUserContext.UserId;
        if (userId == null)
            return Unauthorized();

        var merchant = await _unitOfWork.Merchants.GetByUserIdAsync(userId.Value, cancellationToken);
        if (merchant == null)
            return Forbid();

        var id = await _discountService.CreateAsync(dto, merchant.Id, cancellationToken);
        if (id == null)
            return BadRequest(new { message = "Invalid category or discount data." });

        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

  
    [HttpPut("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Merchant))]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateDiscountDto dto, CancellationToken cancellationToken = default)
    {
        var userId = _currentUserContext.UserId;
        if (userId == null)
            return Unauthorized();

        var merchant = await _unitOfWork.Merchants.GetByUserIdAsync(userId.Value, cancellationToken);
        if (merchant == null)
            return Forbid();

        var success = await _discountService.UpdateAsync(id, dto, merchant.Id, cancellationToken);
        if (!success)
            return BadRequest(new { message = "Discount not found, or you cannot edit it." });

        return NoContent();
    }


    [HttpGet("pending")]
    [Authorize(Roles = nameof(UserRole.Administrator))]
    public async Task<IActionResult> GetPending(CancellationToken cancellationToken = default)
    {
        var discounts = await _discountService.GetPendingForModerationAsync(cancellationToken);
        return Ok(discounts);
    }

  
    [HttpPut("{id:guid}/approve")]
    [Authorize(Roles = nameof(UserRole.Administrator))]
    public async Task<IActionResult> Approve(Guid id, CancellationToken cancellationToken = default)
    {
        var success = await _discountService.ApproveAsync(id, cancellationToken);
        if (!success)
            return BadRequest(new { message = "Discount not found or already approved/rejected." });

        return NoContent();
    }

 
    [HttpPut("{id:guid}/reject")]
    [Authorize(Roles = nameof(UserRole.Administrator))]
    public async Task<IActionResult> Reject(Guid id, [FromBody] RejectDiscountDto dto, CancellationToken cancellationToken = default)
    {
        var success = await _discountService.RejectAsync(id, dto.RejectionReason, cancellationToken);
        if (!success)
            return BadRequest(new { message = "Discount not found or already approved/rejected." });

        return NoContent();
    }

   
    [HttpGet("my")]
    [Authorize(Roles = nameof(UserRole.Merchant))]
    public async Task<IActionResult> GetMy(CancellationToken cancellationToken = default)
    {
        var userId = _currentUserContext.UserId;
        if (userId == null)
            return Unauthorized();

        var merchant = await _unitOfWork.Merchants.GetByUserIdAsync(userId.Value, cancellationToken);
        if (merchant == null)
            return Forbid();

        var discounts = await _discountService.GetByMerchantIdAsync(merchant.Id, cancellationToken);
        return Ok(discounts);
    }
}
