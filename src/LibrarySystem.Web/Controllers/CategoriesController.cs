using LibrarySystem.Application.Abstractions.Services;
using LibrarySystem.Application.Common;
using LibrarySystem.Application.Contracts.Categories;
using LibrarySystem.Domain.Exceptions;
using LibrarySystem.Web.Resources;
using LibrarySystem.Web.ViewModels.Categories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace LibrarySystem.Web.Controllers;

[Authorize(Roles = "Admin,Librarian")]
public sealed class CategoriesController(
    ICategoryService categoryService,
    IStringLocalizer<SharedResource> localizer) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var items = await categoryService.GetAllAsync(cancellationToken);
        var vm = items.Select(a => new CategoryListItemVm { Id = a.Id, Name = a.Name }).ToList();
        return View(vm);
    }

    public IActionResult Create() => View(new CategoryFormVm());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryFormVm vm, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(vm);

        try
        {
            await categoryService.CreateAsync(new CreateCategoryDto(vm.Name), cancellationToken);
            TempData["Success"] = localizer["CategoryCreated"].Value;
            return RedirectToAction(nameof(Index));
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(nameof(vm.Name), ex.Message);
            return View(vm);
        }
    }

    public async Task<IActionResult> Edit(Guid id, CancellationToken cancellationToken)
    {
        var result = await categoryService.GetByIdAsync(id, cancellationToken);
        if (!result.Succeeded || result.Value is null)
            return NotFound();

        return View(new CategoryFormVm { Id = result.Value.Id, Name = result.Value.Name });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, CategoryFormVm vm, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(vm);

        try
        {
            var result = await categoryService.UpdateAsync(new UpdateCategoryDto(id, vm.Name), cancellationToken);
            if (!result.Succeeded && result.ErrorType == ServiceErrorType.NotFound)
                return NotFound();

            TempData["Success"] = localizer["CategoryUpdated"].Value;
            return RedirectToAction(nameof(Index));
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(nameof(vm.Name), ex.Message);
            return View(vm);
        }
    }

    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await categoryService.GetByIdAsync(id, cancellationToken);
        if (!result.Succeeded || result.Value is null)
            return NotFound();

        return View(new CategoryListItemVm { Id = result.Value.Id, Name = result.Value.Name });
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id, CancellationToken cancellationToken)
    {
        var result = await categoryService.DeleteAsync(id, cancellationToken);
        if (!result.Succeeded)
        {
            if (result.ErrorType == ServiceErrorType.NotFound)
                return NotFound();

            TempData["Error"] = localizer[result.ErrorKey ?? "CategoryHasBooks"].Value;
            return RedirectToAction(nameof(Index));
        }

        TempData["Success"] = localizer["AategoryDeleted"].Value;
        return RedirectToAction(nameof(Index));
    }
}