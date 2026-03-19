using BookStoreFinal.Models;
using BookStoreFinal.Data;

namespace BookStoreFinal.Services;

public class PromotionService
{
    private readonly BookStoreContext _context;
    public PromotionService(BookStoreContext context) { _context = context; }

    public void Add(Promotion promo) { _context.Promotions.Add(promo); _context.SaveChanges(); }
    public List<Promotion> GetAll() => _context.Promotions.ToList();
}