using BookStoreFinal.Models;
using BookStoreFinal.Data;

namespace BookStoreFinal.Services;

public class BookService
{
    private readonly BookStoreContext _context;
    public BookService(BookStoreContext context) { _context = context; }

    public void Add(Book book) { _context.Books.Add(book); _context.SaveChanges(); }
    public List<Book> GetAll() => _context.Books.ToList();
}