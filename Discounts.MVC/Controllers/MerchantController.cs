using Discounts.Application.Categories;
using Discounts.Application.Discounts;
using Discounts.Application.Discounts.DTOs;
using Discounts.Application.Merchants;
using Discounts.Application.Merchants.DTOs;
using Discounts.Domain.Common.Contracts;
using Discounts.Domain.Common.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Discounts.MVC.Controllers;

[Authorize(Roles = nameof(UserRole.Merchant))]
public class MerchantController : Controller
{
    private readonly IMerchantService _merchantService;
    private readonly IDiscountService _discountService;
    private readonly ICategoryService _categoryService;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly IUnitOfWork _unitOfWork;

    public MerchantController(
        IMerchantService merchantService,
        IDiscountService discountService,
        ICategoryService categoryService,
        ICurrentUserContext currentUserContext,
        IUnitOfWork unitOfWork)
    {
        _merchantService = merchantService;
        _discountService = discountService;
        _categoryService = categoryService;
        _currentUserContext = currentUserContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<IActionResult> Dashboard(CancellationToken ct)
    {
        var userId = _currentUserContext.UserId;
        if (userId == null) return RedirectToAction("Login", "Account");

        var dashboard = await _merchantService.GetDashboardAsync(userId.Value, ct);
        if (dashboard == null)
        {
            TempData["Error"] = "Merchant profile not found.";
            return RedirectToAction("Index", "Home");
        }
        return View(dashboard);
    }

    public async Task<IActionResult> MyDiscounts(CancellationToken ct)
    {
        var userId = _currentUserContext.UserId;
        if (userId == null) return RedirectToAction("Login", "Account");

        var merchant = await _unitOfWork.Merchants.GetByUserIdAsync(userId.Value, ct);
        if (merchant == null)
        {
            TempData["Error"] = "Merchant profile not found.";
            return RedirectToAction("Index", "Home");
        }

        var discounts = await _discountService.GetByMerchantIdAsync(merchant.Id, ct);
        return View(discounts);
    }

    [HttpGet]
    public async Task<IActionResult> CreateDiscount(CancellationToken ct)
    {
        var categories = await _categoryService.GetAllAsync(ct);
        ViewBag.Categories = categories;
        return View(new CreateDiscountDto { ValidUntil = DateTime.UtcNow.AddDays(7) });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateDiscount(CreateDiscountDto model, CancellationToken ct)
    {
        var userId = _currentUserContext.UserId;
        if (userId == null) return RedirectToAction("Login", "Account");

        var merchant = await _unitOfWork.Merchants.GetByUserIdAsync(userId.Value, ct);
        if (merchant == null)
        {
            TempData["Error"] = "Merchant profile not found.";
            return RedirectToAction("Dashboard");
        }

        if (ModelState.IsValid)
        {
            var id = await _discountService.CreateAsync(model, merchant.Id, ct);
            if (id != null)
            {
                TempData["Success"] = "Discount created successfully. Awaiting approval.";
                return RedirectToAction(nameof(MyDiscounts));
            }
            ModelState.AddModelError(string.Empty, "Invalid category or data.");
        }

        ViewBag.Categories = await _categoryService.GetAllAsync(ct);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> EditDiscount(Guid id, CancellationToken ct)
    {
        var userId = _currentUserContext.UserId;
        if (userId == null) return RedirectToAction("Login", "Account");

        var merchant = await _unitOfWork.Merchants.GetByUserIdAsync(userId.Value, ct);
        if (merchant == null) return RedirectToAction("Dashboard");

        var discount = await _discountService.GetDetailsAsync(id, ct);
        if (discount == null)
        {
            TempData["Error"] = "Discount not found.";
            return RedirectToAction(nameof(MyDiscounts));
        }
        var ownedDiscounts = await _discountService.GetByMerchantIdAsync(merchant.Id, ct);
        if (!ownedDiscounts.Any(d => d.Id == id))
        {
            TempData["Error"] = "Discount not found or you do not have permission to edit it.";
            return RedirectToAction(nameof(MyDiscounts));
        }

        var model = new UpdateDiscountDto
        {
            Title = discount.Title,
            Description = discount.Description,
            CategoryId = discount.CategoryId,
            ImageUrl = discount.ImageUrl,
            OriginalPrice = discount.OriginalPrice,
            DiscountedPrice = discount.DiscountedPrice,
            NumberOfCoupons = discount.NumberOfCoupons,
            Terms = discount.Terms
        };
        ViewBag.Categories = await _categoryService.GetAllAsync(ct);
        ViewBag.DiscountId = id;
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditDiscount(Guid id, UpdateDiscountDto model, CancellationToken ct)
    {
        var userId = _currentUserContext.UserId;
        if (userId == null) return RedirectToAction("Login", "Account");

        var merchant = await _unitOfWork.Merchants.GetByUserIdAsync(userId.Value, ct);
        if (merchant == null) return RedirectToAction("Dashboard");

        if (ModelState.IsValid)
        {
            var success = await _discountService.UpdateAsync(id, model, merchant.Id, ct);
            if (success)
            {
                TempData["Success"] = "Discount updated successfully.";
                return RedirectToAction(nameof(MyDiscounts));
            }
            ModelState.AddModelError(string.Empty, "Discount not found or cannot be edited.");
        }

        ViewBag.Categories = await _categoryService.GetAllAsync(ct);
        ViewBag.DiscountId = id;
        return View(model);
    }

    public async Task<IActionResult> SalesHistory(CancellationToken ct)
    {
        var userId = _currentUserContext.UserId;
        if (userId == null) return RedirectToAction("Login", "Account");

        var merchant = await _unitOfWork.Merchants.GetByUserIdAsync(userId.Value, ct);
        if (merchant == null)
        {
            TempData["Error"] = "Merchant profile not found.";
            return RedirectToAction("Index", "Home");
        }

        var history = await _merchantService.GetSalesHistoryAsync(merchant.Id, ct);
        return View(history ?? new MerchantSalesHistoryDto());
    }
}
