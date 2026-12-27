using LibrarySystem.Application.Interfaces;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Infrastructure.Repositories;

public class AuthorRepository : IAuthorRepository
{
    private readonly LibraryDbContext _context;

    public AuthorRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Author>> GetAllAsync()
    {
        return await _context.Authors
            .AsNoTracking()
            .OrderBy(author => author.Name)
            .ToListAsync();
    }

    public async Task<Author?> GetByIdAsync(int id)
    {
        return await _context.Authors
            .FirstOrDefaultAsync(author => author.Id == id);
    }

    public async Task AddAsync(Author author)
    {
        await _context.Authors.AddAsync(author);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Author author)
    {
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Author author)
    {
        _context.Authors.Remove(author);
        await _context.SaveChangesAsync();
    }

    public Task<bool> ExistsByNameAsync(string name, int? excludingId = null)
    {
        return _context.Authors.AnyAsync(author =>
            author.Name.Trim().ToLower() == name.Trim().ToLower() &&
            (!excludingId.HasValue || author.Id != excludingId.Value));
    }

    public Task<bool> HasBooksAsync(int authorId)
    {
        return _context.Books
            .AnyAsync(book => book.AuthorId == authorId);
    }
}