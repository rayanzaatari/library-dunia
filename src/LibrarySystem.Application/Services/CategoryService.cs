using LibrarySystem.Application.Interfaces;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Common;

namespace LibrarySystem.Application.Services;

public class CategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public Task<IReadOnlyList<Category>> GetAllAsync()
    {
        return _categoryRepository.GetAllAsync();
    }

    public async Task<Category> GetByIdAsync(int id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);

        if (category is null)
            throw new DomainException("Category_NotFound");

        return category;
    }

    public async Task AddAsync(string name)
    {
        if (await _categoryRepository.ExistsByNameAsync(name))
            throw new DomainException("Category_DuplicateName");

        var category = new Category(name);

        await _categoryRepository.AddAsync(category);
    }

    public async Task UpdateAsync(int id, string name)
    {
        var category = await GetByIdAsync(id);

        if (await _categoryRepository.ExistsByNameAsync(name, id))
            throw new DomainException("Category_DuplicateName");

        category.UpdateName(name);

        await _categoryRepository.UpdateAsync(category);
    }

    public async Task DeleteAsync(int id)
    {
        var category = await GetByIdAsync(id);

        if (await _categoryRepository.HasBooksAsync(id))
            throw new DomainException("Category_HasBooks");

        await _categoryRepository.DeleteAsync(category);
    }
}