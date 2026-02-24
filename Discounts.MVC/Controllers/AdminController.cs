using Discounts.Application.Categories;
using Discounts.Application.Categories.DTOs;
using Discounts.Application.Discounts;
using Discounts.Application.Discounts.DTOs;
using Discounts.Application.GlobalSettings;
using Discounts.Application.GlobalSettings.DTOs;
using Discounts.Domain.Common.Contracts;
using Discounts.Domain.Common.Entities;
using Discounts.Domain.Common.Enums;
using Discounts.MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Discounts.MVC.Controllers;

[Authorize(Roles = nameof(UserRole.Administrator))]
public class AdminController : Controller
{
    private readonly UserManager<User> _userManager;
    private readonly IDiscountService _discountService;
    private readonly ICategoryService _categoryService;
    private readonly IGlobalSettingsService _globalSettingsService;
    private readonly IUnitOfWork _unitOfWork;

    public AdminController(
        UserManager<User> userManager,
        IDiscountService discountService,
        ICategoryService categoryService,
        IGlobalSettingsService globalSettingsService,
        IUnitOfWork unitOfWork)
    {
        _userManager = userManager;
        _discountService = discountService;
        _categoryService = categoryService;
        _globalSettingsService = globalSettingsService;
        _unitOfWork = unitOfWork;
    }

    public async Task<IActionResult> Users(CancellationToken ct)
    {
        var users = await _userManager.Users.ToListAsync(ct);
        var viewModels = new List<UserListItemViewModel>();
        foreach (var u in users)
        {
            var roles = await _userManager.GetRolesAsync(u);
            viewModels.Add(new UserListItemViewModel
            {
                Id = u.Id,
                Email = u.Email ?? "",
                FirstName = u.FirstName,
                LastName = u.LastName,
                IsBlocked = u.IsBlocked,
                Role = roles.FirstOrDefault() ?? ""
            });
        }
        return View(viewModels);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BlockUser(Guid id, CancellationToken ct)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user == null) return RedirectToAction(nameof(Users));
        user.IsBlocked = true;
        user.UpdatedAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);
        TempData["Success"] = "User blocked.";
        return RedirectToAction(nameof(Users));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UnblockUser(Guid id, CancellationToken ct)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user == null) return RedirectToAction(nameof(Users));
        user.IsBlocked = false;
        user.UpdatedAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);
        TempData["Success"] = "User unblocked.";
        return RedirectToAction(nameof(Users));
    }

    public async Task<IActionResult> Moderation(CancellationToken ct)
    {
        var pending = await _discountService.GetPendingForModerationAsync(ct);
        return View(pending);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveDiscount(Guid id, CancellationToken ct)
    {
        var success = await _discountService.ApproveAsync(id, ct);
        TempData[success ? "Success" : "Error"] = success ? "Discount approved." : "Could not approve.";
        return RedirectToAction(nameof(Moderation));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectDiscount(Guid id, string rejectionReason, CancellationToken ct)
    {
        var success = await _discountService.RejectAsync(id, rejectionReason ?? "", ct);
        TempData[success ? "Success" : "Error"] = success ? "Discount rejected." : "Could not reject.";
        return RedirectToAction(nameof(Moderation));
    }

    public async Task<IActionResult> Settings(CancellationToken ct)
    {
        var settings = await _globalSettingsService.GetAsync(ct);
        if (settings == null)
        {
            TempData["Error"] = "Settings not found.";
            return RedirectToAction("Index", "Home");
        }
        return View(settings);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Settings(GlobalSettingsDto model, CancellationToken ct)
    {
        if (ModelState.IsValid)
        {
            var success = await _globalSettingsService.UpdateAsync(model, ct);
            TempData[success ? "Success" : "Error"] = success ? "Settings saved." : "Could not save.";
            return RedirectToAction(nameof(Settings));
        }
        return View(model);
    }

    public async Task<IActionResult> Categories(CancellationToken ct)
    {
        var categories = await _categoryService.GetAllAsync(ct);
        return View(categories);
    }

    [HttpGet]
    public IActionResult CreateCategory() => View(new CreateCategoryDto());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCategory(CreateCategoryDto model, CancellationToken ct)
    {
        if (ModelState.IsValid)
        {
            await _categoryService.CreateAsync(model, ct);
            TempData["Success"] = "Category created.";
            return RedirectToAction(nameof(Categories));
        }
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> EditCategory(Guid id, CancellationToken ct)
    {
        var category = await _categoryService.GetByIdAsync(id, ct);
        if (category == null) return RedirectToAction(nameof(Categories));
        ViewBag.CategoryId = id;
        return View(new UpdateCategoryDto { Name = category.Name, Description = category.Description });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditCategory(Guid id, UpdateCategoryDto model, CancellationToken ct)
    {
        if (ModelState.IsValid)
        {
            var success = await _categoryService.UpdateAsync(id, model, ct);
            TempData[success ? "Success" : "Error"] = success ? "Category updated." : "Category not found.";
            return RedirectToAction(nameof(Categories));
        }
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCategory(Guid id, CancellationToken ct)
    {
        var success = await _categoryService.RemoveAsync(id, ct);
        TempData[success ? "Success" : "Error"] = success ? "Category deleted." : "Category not found.";
        return RedirectToAction(nameof(Categories));
    }
}
