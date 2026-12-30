using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Interfaces;

public interface ICategoryRepository
{
    Task<IReadOnlyList<Category>> GetAllAsync();

    Task<Category?> GetByIdAsync(int id);

    Task AddAsync(Category category);

    Task UpdateAsync(Category category);

    Task DeleteAsync(Category category);

    Task<bool> ExistsByNameAsync(string name, int? excludingId = null);

    Task<bool> HasBooksAsync(int categoryId);
}