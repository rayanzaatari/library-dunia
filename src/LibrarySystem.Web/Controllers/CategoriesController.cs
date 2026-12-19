
using LibrarySystem.Application.Services;
using LibrarySystem.Domain.Common;
using LibrarySystem.Web.Models.Categories;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.Web.Controllers;

public class CategoriesController : Controller
{
    private readonly CategoryService _categoryService;

    public CategoriesController(CategoryService categoryService)
    {
        _categoryService = categoryService;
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
        catch (DomainException)
        {
            ModelState.AddModelError(nameof(model.Name), "Invalid category name.");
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
        catch (DomainException)
        {
            ModelState.AddModelError(nameof(model.Name), "Unable to update this category.");
            return View(model);
        }
    }

    // GET: Categories/Delete/5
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
        catch (DomainException)
        {
            TempData["ErrorMessage"] =
                "This category cannot be deleted because it has books.";
        }

        return RedirectToAction(nameof(Index));
    }
}
