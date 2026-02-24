using MyBlazorApp.Models;

namespace MyBlazorApp.Services;

public class BookService
{
    private readonly List<Book> _books = new()
    {
        new Book { Id = 1, Title = "The Pragmatic Programmer", Author = "David Thomas & Andrew Hunt", Year = 1999 },
        new Book { Id = 2, Title = "Clean Code", Author = "Robert C. Martin", Year = 2008 },
        new Book { Id = 3, Title = "Design Patterns", Author = "Gang of Four", Year = 1994 },
    };

    private int _nextId = 4;

    public List<Book> GetAll() => _books.ToList();

    public Book? GetById(int id) => _books.FirstOrDefault(b => b.Id == id);

    public void Add(Book book)
    {
        book.Id = _nextId++;
        _books.Add(book);
    }

    public void Update(Book book)
    {
        var existing = _books.FirstOrDefault(b => b.Id == book.Id);
        if (existing is not null)
        {
            existing.Title = book.Title;
            existing.Author = book.Author;
            existing.Year = book.Year;
        }
    }

    public void Delete(int id)
    {
        var book = _books.FirstOrDefault(b => b.Id == id);
        if (book is not null)
            _books.Remove(book);
    }
}
