using LibrarySystem.Domain.Common;
using LibrarySystem.Application.Interfaces;
using LibrarySystem.Application.Services;
using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Tests.Services;

public class AuthorServiceTests
{
    [Fact]
    public async Task DeleteAsync_WhenAuthorHasBooks_ThrowsDomainException()
    {
        var repository = new FakeAuthorRepository
        {
            HasBooks = true
        };

        var service = new AuthorService(repository);
        var exception = await Assert.ThrowsAsync<DomainException>(
            () => service.DeleteAsync(1));
        Assert.Equal("Author_HasBooks", exception.Code);
    }

    private class FakeAuthorRepository : IAuthorRepository
    {
        public bool HasBooks { get; set; }

        public Task<IReadOnlyList<Author>> GetAllAsync()
            => Task.FromResult<IReadOnlyList<Author>>(new List<Author>());

        public Task<Author?> GetByIdAsync(int id)
            => Task.FromResult<Author?>(new Author("Test Author"));

        public Task AddAsync(Author author) => Task.CompletedTask;

        public Task UpdateAsync(Author author) => Task.CompletedTask;

        public Task DeleteAsync(Author author) => Task.CompletedTask;

        public Task<bool> HasBooksAsync(int authorId)
            => Task.FromResult(HasBooks);
    }
}