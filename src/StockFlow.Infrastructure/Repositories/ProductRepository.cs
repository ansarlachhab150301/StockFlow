using Microsoft.EntityFrameworkCore;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using StockFlow.Domain.Exceptions;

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
    public Task<bool> ExistsAsync(int id, CancellationToken ct)
    => _db.Products.AsNoTracking().AnyAsync(p => p.Id == id, ct);

    public async Task DeleteAsync(Product product, CancellationToken ct)
    {
        var existingProduct = await _db.Products.FindAsync(new object[] { product.Id }, ct);
        if (existingProduct == null)
            throw new NotFoundException("Produit", product.Id);
        _db.Products.Remove(existingProduct);
        await _db.SaveChangesAsync(ct);
    }
    public Task<List<StockMovement>> GetMovementsAsync (int productId, CancellationToken ct)
    => _db.StockMovements.AsNoTracking().Where(m => m.ProductId == productId).ToListAsync(ct);
    public void Add(Product product)
    => _db.Products.Add(product);
}