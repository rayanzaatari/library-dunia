
using LibrarySystem.Application.Services;
using LibrarySystem.Domain.Common;
using LibrarySystem.Infrastructure.Identity;
using LibrarySystem.Web.Models.Categories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace LibrarySystem.Web.Controllers;

[Authorize(Roles = AppRoles.Admin + "," + AppRoles.Librarian)]
public class CategoriesController : Controller
{
    private readonly CategoryService _categoryService;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public CategoriesController(
        CategoryService categoryService,
        IStringLocalizer<SharedResource> localizer)
    {
        _categoryService = categoryService;
        _localizer = localizer;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _categoryService.GetAllAsync();

        var model = categories.Select(category => new CategoryListViewModel
        {
            Id = category.Id,
            Name = category.Name
        }).ToList();

        return View(model);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CategoryFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await _categoryService.AddAsync(model.Name);
            return RedirectToAction(nameof(Index));
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(
                nameof(model.Name),
                _localizer[ex.Message]);

            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var category = await _categoryService.GetByIdAsync(id);

            var model = new CategoryFormViewModel
            {
                Id = category.Id,
                Name = category.Name
            };

            return View(model);
        }
        catch (DomainException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CategoryFormViewModel model)
    {
        if (id != model.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await _categoryService.UpdateAsync(id, model.Name);
            return RedirectToAction(nameof(Index));
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(
                nameof(model.Name),
                _localizer[ex.Message]);

            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var category = await _categoryService.GetByIdAsync(id);

            var model = new CategoryListViewModel
            {
                Id = category.Id,
                Name = category.Name
            };

            return View(model);
        }
        catch (DomainException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _categoryService.DeleteAsync(id);
        }
        catch (DomainException ex)
        {
            TempData["ErrorMessage"] = _localizer[ex.Message].Value;
        }

        return RedirectToAction(nameof(Index));
    }
}
