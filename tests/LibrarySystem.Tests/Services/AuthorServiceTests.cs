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

    [Fact]
    public async Task AddAsync_WhenAuthorNameAlreadyExists_ThrowsDomainException()
    {
        var repository = new FakeAuthorRepository
        {
            NameAlreadyExists = true
        };

        var service = new AuthorService(repository);

        var exception = await Assert.ThrowsAsync<DomainException>(
            () => service.AddAsync("Test Author"));

        Assert.Equal("Author_DuplicateName", exception.Code);
    }

    [Fact]
    public async Task UpdateAsync_WhenAuthorNameAlreadyExists_ThrowsDomainException()
    {
        var repository = new FakeAuthorRepository
        {
            NameAlreadyExists = true
        };

        var service = new AuthorService(repository);

        var exception = await Assert.ThrowsAsync<DomainException>(
            () => service.UpdateAsync(1, "Another Author"));

        Assert.Equal("Author_DuplicateName", exception.Code);
    }

    [Fact]
    public async Task GetByIdAsync_WhenAuthorDoesNotExist_ThrowsDomainException()
    {
        var repository = new FakeAuthorRepository
        {
            AuthorToReturn = null
        };

        var service = new AuthorService(repository);

        var exception = await Assert.ThrowsAsync<DomainException>(
            () => service.GetByIdAsync(999));

        Assert.Equal("Author_NotFound", exception.Code);
    }

    private class FakeAuthorRepository : IAuthorRepository
    {
        public bool HasBooks { get; set; }

        public bool NameAlreadyExists { get; set; }

        public Author? AuthorToReturn { get; set; } = new Author("Test Author");

        public Task<IReadOnlyList<Author>> GetAllAsync()
            => Task.FromResult<IReadOnlyList<Author>>(new List<Author>());

        public Task<Author?> GetByIdAsync(int id)
            => Task.FromResult(AuthorToReturn);

        public Task AddAsync(Author author)
            => Task.CompletedTask;

        public Task UpdateAsync(Author author)
            => Task.CompletedTask;

        public Task DeleteAsync(Author author)
            => Task.CompletedTask;

        public Task<bool> ExistsByNameAsync(string name, int? excludingId = null)
            => Task.FromResult(NameAlreadyExists);

        public Task<bool> HasBooksAsync(int authorId)
            => Task.FromResult(HasBooks);
    }
}