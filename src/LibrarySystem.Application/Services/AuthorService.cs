using LibrarySystem.Application.Interfaces;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Common;

namespace LibrarySystem.Application.Services;

public class AuthorService
{
    private readonly IAuthorRepository _authorRepository;

    public AuthorService(IAuthorRepository authorRepository)
    {
        _authorRepository = authorRepository;
    }

    public Task<IReadOnlyList<Author>> GetAllAsync()
    {
        return _authorRepository.GetAllAsync();
    }

    public async Task<Author> GetByIdAsync(int id)
    {
        var author = await _authorRepository.GetByIdAsync(id);

        if (author is null)
            throw new DomainException("Author_NotFound");

        return author;
    }

    public async Task AddAsync(string name)
    {
        if (await _authorRepository.ExistsByNameAsync(name))
            throw new DomainException("Author_DuplicateName");

        var author = new Author(name);

        await _authorRepository.AddAsync(author);
    }

    public async Task UpdateAsync(int id, string name)
    {
        var author = await GetByIdAsync(id);

        if (await _authorRepository.ExistsByNameAsync(name, id))
            throw new DomainException("Author_DuplicateName");

        author.UpdateName(name);

        await _authorRepository.UpdateAsync(author);
    }

    public async Task DeleteAsync(int id)
    {
        var author = await GetByIdAsync(id);

        if (await _authorRepository.HasBooksAsync(id))
            throw new DomainException("Author_HasBooks");

        await _authorRepository.DeleteAsync(author);
    }
}