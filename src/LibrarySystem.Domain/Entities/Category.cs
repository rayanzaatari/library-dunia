using LibrarySystem.Domain.Common;

namespace LibrarySystem.Domain.Entities;

public class Category
{
    private Category() { }

    public Category(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Category_InvalidName");

        Name = name;
    }

    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;

    private readonly List<Book> _books = new();
    public IReadOnlyCollection<Book> Books => _books;

    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Category_InvalidName");

        Name = name;
    }

    public void AddBook(Book book)
    {
        _books.Add(book);
    }
}