using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Interfaces;

public interface IBookRepository
{
    Task<IReadOnlyList<Book>> GetAllAsync(
        string? search,
        int? categoryId);

    Task<Book?> GetByIdAsync(int id);

    Task<bool> IsbnExistsAsync(
        string isbn,
        int? excludeBookId = null);

    Task AddAsync(Book book, int openingStock);

    Task UpdateAsync(Book book);

    Task DeleteAsync(Book book);
}