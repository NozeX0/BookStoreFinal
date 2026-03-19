using BookStoreFinal.Models;
using BookStoreFinal.Data;

namespace BookStoreFinal.Services;

public class CustomerService
{
    private readonly BookStoreContext _context;
    public CustomerService(BookStoreContext context) { _context = context; }

    public void Add(Customer customer) { _context.Customers.Add(customer); _context.SaveChanges(); }
    public List<Customer> GetAll() => _context.Customers.ToList();

    public void UpdateDiscount(Customer customer)
    {
        customer.TotalSpent += 100;
        customer.DiscountRate = customer.TotalSpent > 500 ? 10 : 0;
        _context.SaveChanges();
    }
}