
using LibrarySystem.Application.Services;
using LibrarySystem.Domain.Common;
using LibrarySystem.Infrastructure.Identity;
using LibrarySystem.Web.Models.Authors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace LibrarySystem.Web.Controllers;

[Authorize(Roles = AppRoles.Admin + "," + AppRoles.Librarian)]
public class AuthorsController : Controller
{
    private readonly AuthorService _authorService;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public AuthorsController(
        AuthorService authorService,
        IStringLocalizer<SharedResource> localizer)
    {
        _authorService = authorService;
        _localizer = localizer;
    }

    public async Task<IActionResult> Index()
    {
        var authors = await _authorService.GetAllAsync();

        var model = authors.Select(author => new AuthorListViewModel
        {
            Id = author.Id,
            Name = author.Name
        }).ToList();

        return View(model);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new AuthorFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AuthorFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await _authorService.AddAsync(model.Name);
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
            var author = await _authorService.GetByIdAsync(id);

            var model = new AuthorFormViewModel
            {
                Id = author.Id,
                Name = author.Name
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
    public async Task<IActionResult> Edit(int id, AuthorFormViewModel model)
    {
        if (id != model.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await _authorService.UpdateAsync(id, model.Name);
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
            var author = await _authorService.GetByIdAsync(id);

            var model = new AuthorListViewModel
            {
                Id = author.Id,
                Name = author.Name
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
            await _authorService.DeleteAsync(id);
        }
        catch (DomainException ex)
        {
            TempData["ErrorMessage"] = _localizer[ex.Message].Value;
        }

        return RedirectToAction(nameof(Index));
    }
}
