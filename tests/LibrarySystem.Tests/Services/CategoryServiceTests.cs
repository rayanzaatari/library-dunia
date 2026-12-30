using LibrarySystem.Application.Interfaces;
using LibrarySystem.Application.Services;
using LibrarySystem.Domain.Common;
using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Tests.Services;

public class CategoryServiceTests
{
    [Fact]
    public async Task DeleteAsync_WhenCategoryHasBooks_ThrowsDomainException()
    {
        var repository = new FakeCategoryRepository
        {
            HasBooks = true
        };

        var service = new CategoryService(repository);

        var exception = await Assert.ThrowsAsync<DomainException>(
            () => service.DeleteAsync(1));

        Assert.Equal("Category_HasBooks", exception.Code);
    }

    [Fact]
    public async Task AddAsync_WhenCategoryNameAlreadyExists_ThrowsDomainException()
    {
        var repository = new FakeCategoryRepository
        {
            NameAlreadyExists = true
        };

        var service = new CategoryService(repository);

        var exception = await Assert.ThrowsAsync<DomainException>(
            () => service.AddAsync("Test Category"));

        Assert.Equal("Category_DuplicateName", exception.Code);
    }

    [Fact]
    public async Task UpdateAsync_WhenCategoryNameAlreadyExists_ThrowsDomainException()
    {
        var repository = new FakeCategoryRepository
        {
            NameAlreadyExists = true
        };

        var service = new CategoryService(repository);

        var exception = await Assert.ThrowsAsync<DomainException>(
            () => service.UpdateAsync(1, "Another Category"));

        Assert.Equal("Category_DuplicateName", exception.Code);
    }

    [Fact]
    public async Task GetByIdAsync_WhenCategoryDoesNotExist_ThrowsDomainException()
    {
        var repository = new FakeCategoryRepository
        {
            CategoryToReturn = null
        };

        var service = new CategoryService(repository);

        var exception = await Assert.ThrowsAsync<DomainException>(
            () => service.GetByIdAsync(999));

        Assert.Equal("Category_NotFound", exception.Code);
    }

    private class FakeCategoryRepository : ICategoryRepository
    {
        public bool HasBooks { get; set; }

        public bool NameAlreadyExists { get; set; }

        public Category? CategoryToReturn { get; set; } = new Category("Test Category");

        public Task<IReadOnlyList<Category>> GetAllAsync()
            => Task.FromResult<IReadOnlyList<Category>>(new List<Category>());

        public Task<Category?> GetByIdAsync(int id)
            => Task.FromResult(CategoryToReturn);

        public Task AddAsync(Category category)
            => Task.CompletedTask;

        public Task UpdateAsync(Category category)
            => Task.CompletedTask;

        public Task DeleteAsync(Category category)
            => Task.CompletedTask;

        public Task<bool> ExistsByNameAsync(string name, int? excludingId = null)
            => Task.FromResult(NameAlreadyExists);

        public Task<bool> HasBooksAsync(int categoryId)
            => Task.FromResult(HasBooks);
    }
}