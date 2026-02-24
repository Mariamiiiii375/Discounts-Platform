using Discounts.Application.Categories;
using Discounts.Application.Discounts;
using Discounts.Application.Purchases;
using Discounts.Application.Reservations;
using Discounts.Domain.Common.Contracts;
using Discounts.Domain.Common.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Discounts.MVC.Controllers;

public class CustomerController : Controller
{
    private readonly IDiscountService _discountService;
    private readonly ICategoryService _categoryService;
    private readonly IReservationService _reservationService;
    private readonly IPurchaseService _purchaseService;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly IUnitOfWork _unitOfWork;

    public CustomerController(
        IDiscountService discountService,
        ICategoryService categoryService,
        IReservationService reservationService,
        IPurchaseService purchaseService,
        ICurrentUserContext currentUserContext,
        IUnitOfWork unitOfWork)
    {
        _discountService = discountService;
        _categoryService = categoryService;
        _reservationService = reservationService;
        _purchaseService = purchaseService;
        _currentUserContext = currentUserContext;
        _unitOfWork = unitOfWork;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Browse(Guid? categoryId, decimal? minPrice, decimal? maxPrice, CancellationToken ct = default)
    {
        ViewBag.Categories = await _categoryService.GetAllAsync(ct);
        ViewBag.CategoryId = categoryId;
        ViewBag.MinPrice = minPrice;
        ViewBag.MaxPrice = maxPrice;

        var discounts = await _discountService.GetApprovedAsync(categoryId, minPrice, maxPrice, ct);
        return View(discounts);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(Guid id, CancellationToken ct)
    {
        var discount = await _discountService.GetDetailsAsync(id, ct);
        if (discount == null)
        {
            TempData["Error"] = "Discount not found.";
            return RedirectToAction(nameof(Browse));
        }

        if (User.Identity?.IsAuthenticated == true && _currentUserContext.UserId.HasValue)
        {
            var alreadyPurchased = await _unitOfWork.Purchases.ExistsByUserAndDiscountAsync(_currentUserContext.UserId.Value, id, ct);
            ViewBag.AlreadyPurchased = alreadyPurchased;
        }

        return View(discount);
    }

    [Authorize(Roles = nameof(UserRole.Customer))]
    public async Task<IActionResult> MyCoupons(CancellationToken ct)
    {
        var userId = _currentUserContext.UserId;
        if (userId == null) return RedirectToAction("Login", "Account");

        var coupons = await _purchaseService.GetByUserIdAsync(userId.Value, ct);
        return View(coupons);
    }

    [Authorize(Roles = nameof(UserRole.Customer))]
    public async Task<IActionResult> MyReservations(CancellationToken ct)
    {
        var userId = _currentUserContext.UserId;
        if (userId == null) return RedirectToAction("Login", "Account");

        var reservations = await _reservationService.GetByUserIdAsync(userId.Value, ct);
        return View(reservations);
    }

    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Customer))]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reserve(Guid discountId, CancellationToken ct)
    {
        var userId = _currentUserContext.UserId;
        if (userId == null) return RedirectToAction("Login", "Account");

        var id = await _reservationService.CreateAsync(userId.Value, discountId, ct);
        if (id != null)
        {
            TempData["Success"] = "Reservation created. Complete purchase before it expires.";
        }
        else
        {
            TempData["Error"] = "Could not reserve. Discount may be unavailable or out of coupons.";
        }
        return RedirectToAction(nameof(MyReservations));
    }

    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Customer))]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Purchase(Guid discountId, CancellationToken ct)
    {
        var userId = _currentUserContext.UserId;
        if (userId == null) return RedirectToAction("Login", "Account");

        var coupon = await _purchaseService.PurchaseAsync(userId.Value, discountId, ct);
        if (coupon != null)
        {
            TempData["Success"] = $"Purchase complete! Your code: {coupon.Code}";
        }
        else
        {
            TempData["Error"] = "Could not purchase. Discount may be unavailable or out of coupons.";
        }
        return RedirectToAction(nameof(MyCoupons));
    }

    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Customer))]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelReservation(Guid id, CancellationToken ct)
    {
        var userId = _currentUserContext.UserId;
        if (userId == null) return RedirectToAction("Login", "Account");

        var success = await _reservationService.CancelAsync(id, userId.Value, ct);
        TempData[success ? "Success" : "Error"] = success ? "Reservation cancelled." : "Could not cancel.";
        return RedirectToAction(nameof(MyReservations));
    }
}
