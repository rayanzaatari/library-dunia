
using LibrarySystem.Application.Interfaces;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Infrastructure.Repositories;

public class BookRepository : IBookRepository
{
    private readonly LibraryDbContext _context;

    public BookRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Book>> GetAllAsync(
        string? search,
        int? categoryId)
    {
        var query = _context.Books
            .AsNoTracking()
            .Include(book => book.Author)
            .Include(book => book.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();

            query = query.Where(book =>
                book.Title.Contains(term) ||
                book.Isbn.Contains(term) ||
                book.Author!.Name.Contains(term));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(book =>
                book.CategoryId == categoryId.Value);
        }

        return await query
            .OrderBy(book => book.Title)
            .ToListAsync();
    }

    public async Task<Book?> GetByIdAsync(int id)
    {
        return await _context.Books
            .Include(book => book.Author)
            .Include(book => book.Category)
            .FirstOrDefaultAsync(book => book.Id == id);
    }

    public Task<bool> IsbnExistsAsync(
        string isbn,
        int? excludeBookId = null)
    {
        return _context.Books.AnyAsync(book =>
            book.Isbn == isbn &&
            (!excludeBookId.HasValue ||
             book.Id != excludeBookId.Value));
    }

    public async Task AddAsync(Book book, int openingStock)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        await _context.Books.AddAsync(book);
        await _context.SaveChangesAsync();

        if (openingStock > 0)
        {
            var movement = new StockMovement(
                book.Id,
                openingStock,
                "Opening Stock",
                DateTime.UtcNow);

            await _context.StockMovements.AddAsync(movement);
            await _context.SaveChangesAsync();
        }

        await transaction.CommitAsync();
    }

    public async Task UpdateAsync(Book book)
    {
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Book book)
    {
        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
    }
}
