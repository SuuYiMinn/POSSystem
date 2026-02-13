using POSSystem.Data;
using POSSystem.Models;
using Microsoft.EntityFrameworkCore;

public class SaleRepository : ISaleRepository
{
    private readonly ApplicationDbContext _context;

    public SaleRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public void Add(Sale sale)
    {
        _context.Sales.Add(sale);
    }

    public Sale GetById(int id)
    {
        return _context.Sales.Find(id);
    }

    public Sale GetByIdWithItems(int id)
    {
        return _context.Sales
            .Include(s => s.SaleItems)
                .ThenInclude(si => si.Product)
            .Include(s => s.User)
            .FirstOrDefault(s => s.SaleId == id);
    }

    public void Save()
    {
        _context.SaveChanges();
    }
}
