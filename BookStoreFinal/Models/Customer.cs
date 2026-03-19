namespace BookStoreFinal.Models;

public class Customer
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public decimal TotalSpent { get; set; } = 0;
    public decimal DiscountRate { get; set; } = 0;
}