using Microsoft.EntityFrameworkCore;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;

namespace StockFlow.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _db;

    public ProductRepository(AppDbContext db)
    {
        _db = db;
    }
    public Task<List<Product>> GetAllAsync(CancellationToken ct)
    => _db.Products.AsNoTracking().OrderBy(p => p.Name).ToListAsync(ct);

    public Task<Product?> GetDetailsAsync(int id, CancellationToken ct)
    => _db.Products.AsNoTracking()
    .Include(p => p.Category)
    .Include(p => p.ProductSuppliers).ThenInclude(ps => ps.Supplier)
    .AsSplitQuery()
    .FirstOrDefaultAsync(p => p.Id == id, ct);

    public Task<Product?> GetByIdAsync(int id, CancellationToken ct)
    => _db.Products.FirstOrDefaultAsync(p => p.Id == id, ct);

    public Task<List<Product>> GetLowStockAsync(CancellationToken ct)
    => _db.Products.AsNoTracking()
    .Where(p => p.IsActive && p.Quantity <= p.ReorderLevel)
    .OrderBy(p => p.Quantity).ToListAsync(ct);

    public Task<bool> SkuExistsAsync(string sku, CancellationToken ct)
    => _db.Products.AsNoTracking().AnyAsync(p => p.Sku == sku, ct);

    public void Add(Product product)
    => _db.Products.Add(product);
}