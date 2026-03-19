using BookStoreFinal.Models;
using BookStoreFinal.Data;

namespace BookStoreFinal.Services;

public class SaleService
{
    private readonly BookStoreContext _context;
    public SaleService(BookStoreContext context) { _context = context; }

    public void SellBook(int bookId, int customerId)
    {
        var book = _context.Books.Find(bookId);
        if (book == null) return;
        _context.Sales.Add(new Sale { BookId = bookId, CustomerId = customerId, SalePrice = book.Price });
        _context.SaveChanges();
    }
}