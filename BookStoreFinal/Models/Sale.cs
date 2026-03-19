namespace BookStoreFinal.Models;

public class Sale
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public int CustomerId { get; set; }
    public DateTime SaleDate { get; set; }
    public decimal SalePrice { get; set; }
}