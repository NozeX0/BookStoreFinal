using System;
using System.Linq;
using System.Text;
using BookStoreFinal.Data;
using BookStoreFinal.Models;
using BookStoreFinal.Services;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Console.WriteLine("=== BookStore проект запущен ===");

        using var context = new BookStoreContext();
        context.Database.EnsureCreated();

        var bookService = new BookService(context);
        var customerService = new CustomerService(context);
        var saleService = new SaleService(context);
        var promoService = new PromotionService(context);

        SeedData(context);

        while (true)
        {
            Console.WriteLine("\n=======================================");
            Console.WriteLine("           МЕНЮ КНИГАРНІ              ");
            Console.WriteLine("=======================================");
            Console.WriteLine("  1  - Все книги");
            Console.WriteLine("  2  - Добавить книгу");
            Console.WriteLine("  3  - Продать книгу");
            Console.WriteLine("  4  - Все клиенты");
            Console.WriteLine("  5  - Добавить клиента");
            Console.WriteLine("  6  - Акции");
            Console.WriteLine("  7  - Добавить акцию");
            Console.WriteLine("  8  - Список продаж");
            Console.WriteLine("  0  - Выход");
            Console.WriteLine("=======================================");
            Console.Write("Выберите пункт: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1": ShowBooks(bookService); break;
                case "2": AddBook(bookService); break;
                case "3": SellBook(bookService, customerService, saleService); break;
                case "4": ShowCustomers(customerService); break;
                case "5": AddCustomer(customerService); break;
                case "6": ShowPromotions(promoService); break;
                case "7": AddPromotion(promoService); break;
                case "8": ShowSales(context); break;
                case "0": return;
                default: Console.WriteLine("Неверный выбор!"); break;
            }
        }
    }

    static void SeedData(BookStoreContext context)
    {
        if (context.Books.Any() || context.Customers.Any() || context.Promotions.Any())
            return;

        context.Books.AddRange(
            new Book
            {
                Title = "Володар перснів",
                AuthorFullName = "Джон Толкін",
                Genre = "Фентезі",
                Price = 400,
                Cost = 200,
                PageCount = 1000,
                Publisher = "A",
                Year = 1954
            },
            new Book
            {
                Title = "Гаррі Поттер",
                AuthorFullName = "Дж. К. Роулінг",
                Genre = "Фентезі",
                Price = 350,
                Cost = 180,
                PageCount = 800,
                Publisher = "B",
                Year = 1997
            }
        );

        context.Customers.AddRange(
            new Customer { FullName = "Іван Іванов", Email = "ivan@mail.com" },
            new Customer { FullName = "Олена Петрова", Email = "olena@mail.com" }
        );

        context.Promotions.Add(
            new Promotion
            {
                Name = "Фентезі тиждень",
                Genre = "Фентезі",
                DiscountPercent = 10,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(7)
            }
        );

        context.SaveChanges();
    }

    static void ShowBooks(BookService bookService)
    {
        var books = bookService.GetAll();
        if (!books.Any()) { Console.WriteLine("Книг нет!"); return; }

        Console.WriteLine("\n--- Список книг ---");
        foreach (var b in books)
            Console.WriteLine($"{b.Id} | {b.Title} | {b.AuthorFullName} | {b.Genre} | {b.Price}");
    }

    static void AddBook(BookService bookService)
    {
        Console.Write("Название: "); var title = Console.ReadLine()!;
        Console.Write("Автор: "); var author = Console.ReadLine()!;
        Console.Write("Жанр: "); var genre = Console.ReadLine()!;
        Console.Write("Цена: "); var price = decimal.Parse(Console.ReadLine()!);

        bookService.Add(new Book { Title = title, AuthorFullName = author, Genre = genre, Price = price });
        Console.WriteLine("Книга добавлена!");
    }

    static void SellBook(BookService bookService, CustomerService customerService, SaleService saleService)
    {
        var book = bookService.GetAll().FirstOrDefault();
        var customer = customerService.GetAll().FirstOrDefault();

        if (book == null || customer == null)
        {
            Console.WriteLine("Нет данных!");
            return;
        }

        saleService.SellBook(book.Id, customer.Id);
        customerService.UpdateDiscount(customer);

        Console.WriteLine("Продажа выполнена!");
    }

    static void ShowCustomers(CustomerService customerService)
    {
        var customers = customerService.GetAll();
        foreach (var c in customers)
            Console.WriteLine($"{c.Id} | {c.FullName} | {c.TotalSpent} | {c.DiscountRate}%");
    }

    static void AddCustomer(CustomerService customerService)
    {
        Console.Write("Имя: "); var name = Console.ReadLine()!;
        Console.Write("Email: "); var email = Console.ReadLine()!;
        customerService.Add(new Customer { FullName = name, Email = email });
        Console.WriteLine("Клиент добавлен!");
    }

    static void ShowPromotions(PromotionService promoService)
    {
        var promos = promoService.GetAll();
        foreach (var p in promos)
            Console.WriteLine($"{p.Id} | {p.Name} | {p.DiscountPercent}%");
    }

    static void AddPromotion(PromotionService promoService)
    {
        Console.Write("Название: "); var name = Console.ReadLine()!;
        Console.Write("Жанр: "); var genre = Console.ReadLine()!;
        Console.Write("Скидка: "); var discount = decimal.Parse(Console.ReadLine()!);

        promoService.Add(new Promotion
        {
            Name = name,
            Genre = genre,
            DiscountPercent = discount,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(7)
        });

        Console.WriteLine("Акция добавлена!");
    }

    static void ShowSales(BookStoreContext context)
    {
        var sales = context.Sales.ToList();
        foreach (var s in sales)
            Console.WriteLine($"{s.Id} | BookId:{s.BookId} | CustomerId:{s.CustomerId} | {s.SalePrice}");
    }
}