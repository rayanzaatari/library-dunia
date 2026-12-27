using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Interfaces;

public interface IAuthorRepository
{
    Task<IReadOnlyList<Author>> GetAllAsync();

    Task<Author?> GetByIdAsync(int id);

    Task AddAsync(Author author);

    Task UpdateAsync(Author author);

    Task DeleteAsync(Author author);

    Task<bool> ExistsByNameAsync(string name, int? excludingId = null);

    Task<bool> HasBooksAsync(int authorId);
}