using Microsoft.EntityFrameworkCore;
using BookStoreFinal.Models;

namespace BookStoreFinal.Data;

public class BookStoreContext : DbContext
{
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<Promotion> Promotions => Set<Promotion>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            @"Server=(localdb)\MSSQLLocalDB;Database=BookStoreDB;Trusted_Connection=True;"
        );
    }
}