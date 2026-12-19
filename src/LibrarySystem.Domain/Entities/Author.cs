using LibrarySystem.Domain.Common;

namespace LibrarySystem.Domain.Entities;

public class Author
{
    private Author() { }

    public Author(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Author_InvalidName");

        Name = name;
    }

    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;

    private readonly List<Book> _books = new();
    public IReadOnlyCollection<Book> Books => _books;

    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Author_InvalidName");

        Name = name;
    }

    public void AddBook(Book book)
    {
        _books.Add(book);
    }
}