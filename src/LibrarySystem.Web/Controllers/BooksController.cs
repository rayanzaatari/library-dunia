using LibrarySystem.Application.Services;
using LibrarySystem.Domain.Common;
using LibrarySystem.Infrastructure.Identity;
using LibrarySystem.Web.Models.Books;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LibrarySystem.Web.Controllers;

[Authorize]
public class BooksController : Controller
{
    private readonly BookService _bookService;
    private readonly AuthorService _authorService;
    private readonly CategoryService _categoryService;

    public BooksController(
        BookService bookService,
        AuthorService authorService,
        CategoryService categoryService)
    {
        _bookService = bookService;
        _authorService = authorService;
        _categoryService = categoryService;
    }

    public async Task<IActionResult> Index(
        string? search,
        int? categoryId)
    {
        var books = await _bookService.GetAllAsync(search, categoryId);

        var model = books.Select(book => new BookListViewModel
        {
            Id = book.Id,
            Isbn = book.Isbn,
            Title = book.Title,
            AuthorName = book.Author?.Name ?? string.Empty,
            CategoryName = book.Category?.Name ?? string.Empty,
            TotalCopies = book.TotalCopies,
            AvailableCopies = book.AvailableCopies
        }).ToList();

        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        try
        {
            var book = await _bookService.GetByIdAsync(id);

            var model = new BookDetailsViewModel
            {
                Id = book.Id,
                Isbn = book.Isbn,
                Title = book.Title,
                AuthorName = book.Author?.Name ?? string.Empty,
                CategoryName = book.Category?.Name ?? string.Empty,
                TotalCopies = book.TotalCopies,
                AvailableCopies = book.AvailableCopies
            };

            return View(model);
        }
        catch (DomainException)
        {
            return NotFound();
        }
    }

    [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Librarian)]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new BookFormViewModel();

        await PopulateDropdownsAsync(model);

        return View(model);
    }

    [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Librarian)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync(model);
            return View(model);
        }

        try
        {
            await _bookService.AddAsync(
                model.Isbn,
                model.Title,
                model.AuthorId,
                model.CategoryId,
                model.OpeningStock);

            return RedirectToAction(nameof(Index));
        }
        catch (DomainException)
        {
            ModelState.AddModelError(
                nameof(model.Isbn),
                "Unable to create this book. Check the ISBN, author, and category.");

            await PopulateDropdownsAsync(model);
            return View(model);
        }
    }

    [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Librarian)]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var book = await _bookService.GetByIdAsync(id);

            var model = new BookFormViewModel
            {
                Id = book.Id,
                Isbn = book.Isbn,
                Title = book.Title,
                AuthorId = book.AuthorId,
                CategoryId = book.CategoryId
            };

            await PopulateDropdownsAsync(model);

            return View(model);
        }
        catch (DomainException)
        {
            return NotFound();
        }
    }

    [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Librarian)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        BookFormViewModel model)
    {
        if (id != model.Id)
            return BadRequest();

        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync(model);
            return View(model);
        }

        try
        {
            await _bookService.UpdateAsync(
                id,
                model.Isbn,
                model.Title,
                model.AuthorId,
                model.CategoryId);

            return RedirectToAction(nameof(Index));
        }
        catch (DomainException)
        {
            ModelState.AddModelError(
                nameof(model.Isbn),
                "Unable to update this book. Check the ISBN, author, and category.");

            await PopulateDropdownsAsync(model);
            return View(model);
        }
    }

    private async Task PopulateDropdownsAsync(BookFormViewModel model)
    {
        var authors = await _authorService.GetAllAsync();
        var categories = await _categoryService.GetAllAsync();

        model.Authors = authors.Select(author =>
            new SelectListItem(author.Name, author.Id.ToString()));

        model.Categories = categories.Select(category =>
            new SelectListItem(category.Name, category.Id.ToString()));
    }
}