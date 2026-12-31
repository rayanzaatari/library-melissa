using LibrarySystem.Infrastructure.Identity;
using LibrarySystem.Web.Resources;
using LibrarySystem.Web.ViewsModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LibrarySystem.Web.Controllers;

[Authorize(Roles = "Admin")]
public sealed class UsersController : Controller
{
    private const string AdminRole = "Admin";
    private const string LibrarianRole = "Librarian";

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public UsersController(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IStringLocalizer<SharedResource> localizer)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _localizer = localizer;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var currentUserId = _userManager.GetUserId(User);
        var users = await _userManager.Users
            .OrderBy(u => u.FullName)
            .ThenBy(u => u.Email)
            .ToListAsync();

        var items = new List<UserListItemViewModel>(users.Count);
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            items.Add(new UserListItemViewModel(
                user.Id,
                user.FullName,
                user.Email ?? string.Empty,
                roles.ToList(),
                user.IsActive,
                user.Id == currentUserId));
        }

        ViewBag.AvailableRoles = await _roleManager.Roles
            .Select(r => r.Name!)
            .OrderBy(n => n)
            .ToListAsync();

        return View(items);
    }

    [HttpGet]
    public IActionResult CreateLibrarian()
    {
        return View(new CreateLibrarianViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateLibrarian(CreateLibrarianViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var email = model.Email.Trim();
        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = model.FullName.Trim(),
            IsActive = true,
            EmailConfirmed = true
        };

        var createResult = await _userManager.CreateAsync(user, model.Password);
        if (!createResult.Succeeded)
        {
            foreach (var error in createResult.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }

        if (!await _roleManager.RoleExistsAsync(LibrarianRole))
            await _roleManager.CreateAsync(new IdentityRole(LibrarianRole));

        await _userManager.AddToRoleAsync(user, LibrarianRole);
        TempData["StatusMessage"] = _localizer["LibrarianCreated", user.Email ?? string.Empty].Value;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeRole(ChangeUserRoleViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.UserId) || string.IsNullOrWhiteSpace(model.NewRole))
        {
            TempData["ErrorMessage"] = _localizer["InvalidUserOrRole"].Value;
            return RedirectToAction(nameof(Index));
        }

        var user = await _userManager.FindByIdAsync(model.UserId);
        if (user is null)
            return NotFound();

        if (!await _roleManager.RoleExistsAsync(model.NewRole))
        {
            TempData["ErrorMessage"] = _localizer["RoleDoesNotExist", model.NewRole].Value;
            return RedirectToAction(nameof(Index));
        }

        var currentUserId = _userManager.GetUserId(User);
        if (user.Id == currentUserId &&
            await _userManager.IsInRoleAsync(user, AdminRole) &&
            !string.Equals(model.NewRole, AdminRole, StringComparison.OrdinalIgnoreCase))
        {
            TempData["ErrorMessage"] = _localizer["CannotDemoteSelf"].Value;
            return RedirectToAction(nameof(Index));
        }

        var currentRoles = await _userManager.GetRolesAsync(user);
        if (currentRoles.Count > 0)
            await _userManager.RemoveFromRolesAsync(user, currentRoles);

        await _userManager.AddToRoleAsync(user, model.NewRole);
        await _userManager.UpdateSecurityStampAsync(user);

        TempData["StatusMessage"] = _localizer["RoleUpdated", user.Email ?? string.Empty, model.NewRole].Value;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
            return NotFound();

        if (user.Id == _userManager.GetUserId(User))
        {
            TempData["ErrorMessage"] = _localizer["CannotDeactivateSelf"].Value;
            return RedirectToAction(nameof(Index));
        }

        user.IsActive = false;
        await _userManager.UpdateAsync(user);
        await _userManager.SetLockoutEnabledAsync(user, true);
        await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
        await _userManager.UpdateSecurityStampAsync(user);

        TempData["StatusMessage"] = _localizer["UserDeactivated", user.Email ?? string.Empty].Value;
        return RedirectToAction(nameof(Index));
    }
}