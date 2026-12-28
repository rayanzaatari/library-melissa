using LibrarySystem.Application.Abstractions.Services;
using LibrarySystem.Application.Common;
using LibrarySystem.Application.Contracts.Authors;
using LibrarySystem.Domain.Exceptions;
using LibrarySystem.Web.Resources;
using LibrarySystem.Web.ViewModels.Authors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace LibrarySystem.Web.Controllers;

[Authorize(Roles = "Admin,Librarian")]
public sealed class AuthorsController(
    IAuthorService authorService,
    IStringLocalizer<SharedResource> localizer) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var items = await authorService.GetAllAsync(cancellationToken);
        var vm = items.Select(a => new AuthorListItemVm { Id = a.Id, Name = a.Name }).ToList();
        return View(vm);
    }

    public IActionResult Create() => View(new AuthorFormVm());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AuthorFormVm vm, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(vm);

        try
        {
            await authorService.CreateAsync(new CreateAuthorDto(vm.Name), cancellationToken);
            TempData["Success"] = localizer["AuthorCreated"].Value;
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
        var result = await authorService.GetByIdAsync(id, cancellationToken);
        if (!result.Succeeded || result.Value is null)
            return NotFound();

        return View(new AuthorFormVm { Id = result.Value.Id, Name = result.Value.Name });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, AuthorFormVm vm, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(vm);

        try
        {
            var result = await authorService.UpdateAsync(new UpdateAuthorDto(id, vm.Name), cancellationToken);
            if (!result.Succeeded && result.ErrorType == ServiceErrorType.NotFound)
                return NotFound();

            TempData["Success"] = localizer["AuthorUpdated"].Value;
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
        var result = await authorService.GetByIdAsync(id, cancellationToken);
        if (!result.Succeeded || result.Value is null)
            return NotFound();

        return View(new AuthorListItemVm { Id = result.Value.Id, Name = result.Value.Name });
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id, CancellationToken cancellationToken)
    {
        var result = await authorService.DeleteAsync(id, cancellationToken);
        if (!result.Succeeded)
        {
            if (result.ErrorType == ServiceErrorType.NotFound)
                return NotFound();

            TempData["Error"] = localizer[result.ErrorKey ?? "AuthorHasBooks"].Value;
            return RedirectToAction(nameof(Index));
        }

        TempData["Success"] = localizer["AuthorDeleted"].Value;
        return RedirectToAction(nameof(Index));
    }
}