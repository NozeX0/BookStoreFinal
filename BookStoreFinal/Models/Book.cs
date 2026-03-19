namespace BookStoreFinal.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string AuthorFullName { get; set; } = "";
    public string Genre { get; set; } = "";
    public decimal Price { get; set; }
    public decimal Cost { get; set; }
    public int PageCount { get; set; }
    public string Publisher { get; set; } = "";
    public int Year { get; set; }
}