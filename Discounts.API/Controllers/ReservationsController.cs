using Discounts.Application.Reservations;
using Discounts.Application.Reservations.DTOs;
using Discounts.Domain.Common.Contracts;
using Discounts.Domain.Common.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Discounts.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    private readonly IReservationService _reservationService;
    private readonly ICurrentUserContext _currentUserContext;

    public ReservationsController(
        IReservationService reservationService,
        ICurrentUserContext currentUserContext)
    {
        _reservationService = reservationService;
        _currentUserContext = currentUserContext;
    }

   
    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Customer))]
    public async Task<IActionResult> Create([FromBody] CreateReservationDto dto, CancellationToken cancellationToken = default)
    {
        var userId = _currentUserContext.UserId;
        if (userId == null)
            return Unauthorized();

        var id = await _reservationService.CreateAsync(userId.Value, dto.DiscountId, cancellationToken);
        if (id == null)
            return BadRequest(new { message = "Discount not found, not approved, or no coupons left." });

        return Created($"/api/reservations/{id}", new { id });
    }

  
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Customer))]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken = default)
    {
        var userId = _currentUserContext.UserId;
        if (userId == null)
            return Unauthorized();

        var success = await _reservationService.CancelAsync(id, userId.Value, cancellationToken);
        if (!success)
            return NotFound(new { message = "Reservation not found or you cannot cancel it." });

        return NoContent();
    }

    
    [HttpGet("my")]
    [Authorize(Roles = nameof(UserRole.Customer))]
    public async Task<IActionResult> GetMy(CancellationToken cancellationToken = default)
    {
        var userId = _currentUserContext.UserId;
        if (userId == null)
            return Unauthorized();

        var reservations = await _reservationService.GetByUserIdAsync(userId.Value, cancellationToken);
        return Ok(reservations);
    }
}
