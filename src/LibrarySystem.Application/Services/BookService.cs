
using LibrarySystem.Application.Interfaces;
using LibrarySystem.Domain.Common;
using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Services;

public class BookService
{
    private readonly IBookRepository _bookRepository;
    private readonly IAuthorRepository _authorRepository;
    private readonly ICategoryRepository _categoryRepository;

    public BookService(
        IBookRepository bookRepository,
        IAuthorRepository authorRepository,
        ICategoryRepository categoryRepository)
    {
        _bookRepository = bookRepository;
        _authorRepository = authorRepository;
        _categoryRepository = categoryRepository;
    }

    public Task<IReadOnlyList<Book>> GetAllAsync(
        string? search,
        int? categoryId)
    {
        return _bookRepository.GetAllAsync(search, categoryId);
    }

    public async Task<Book> GetByIdAsync(int id)
    {
        var book = await _bookRepository.GetByIdAsync(id);

        if (book is null)
            throw new DomainException("Book_NotFound");

        return book;
    }

    public async Task AddAsync(
        string isbn,
        string title,
        int authorId,
        int categoryId,
        int openingStock)
    {
        if (openingStock < 0)
            throw new DomainException("Stock_QuantityMustBePositive");

        isbn = isbn.Trim();

        if (await _bookRepository.IsbnExistsAsync(isbn))
            throw new DomainException("Book_DuplicateIsbn");

        if (await _authorRepository.GetByIdAsync(authorId) is null)
            throw new DomainException("Author_NotFound");

        if (await _categoryRepository.GetByIdAsync(categoryId) is null)
            throw new DomainException("Category_NotFound");

        var book = new Book(isbn, title, authorId, categoryId);

        if (openingStock > 0)
            book.AddCopies(openingStock);

        await _bookRepository.AddAsync(book, openingStock);
    }

    public async Task UpdateAsync(
        int id,
        string isbn,
        string title,
        int authorId,
        int categoryId)
    {
        isbn = isbn.Trim();

        var book = await GetByIdAsync(id);

        if (await _bookRepository.IsbnExistsAsync(isbn, id))
            throw new DomainException("Book_DuplicateIsbn");

        if (await _authorRepository.GetByIdAsync(authorId) is null)
            throw new DomainException("Author_NotFound");

        if (await _categoryRepository.GetByIdAsync(categoryId) is null)
            throw new DomainException("Category_NotFound");

        book.UpdateDetails(isbn, title, authorId, categoryId);

        await _bookRepository.UpdateAsync(book);
    }
}
