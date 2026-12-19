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

    private class FakeCategoryRepository : ICategoryRepository
    {
        public bool HasBooks { get; set; }

        public Task<IReadOnlyList<Category>> GetAllAsync()
            => Task.FromResult<IReadOnlyList<Category>>(new List<Category>());

        public Task<Category?> GetByIdAsync(int id)
            => Task.FromResult<Category?>(new Category("Test Category"));

        public Task AddAsync(Category category) => Task.CompletedTask;

        public Task UpdateAsync(Category category) => Task.CompletedTask;

        public Task DeleteAsync(Category category) => Task.CompletedTask;

        public Task<bool> HasBooksAsync(int categoryId)
            => Task.FromResult(HasBooks);
    }
}