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
    public async Task<PagedResult<ProductReadDto>> GetPagedAsync(ProductQuery query, CancellationToken ct)
    {
        // Rien n'est exécuté ici : on construit la requête
        var q = _db.Products.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(query.Search))
            q = q.Where(p => p.Name.Contains(query.Search) || p.Sku == query.Search);
        if (query.CategoryId is int categoryId)
            q = q.Where(p => p.CategoryId == categoryId);
        if (query.ActiveOnly)
            q = q.Where(p => p.IsActive);
        var total = await q.CountAsync(ct); // SELECT COUNT(*)
        var items = await ApplySorting(q, query.Sort)
        .Skip((query.Page - 1) * query.PageSize) // OFFSET
        .Take(query.PageSize) // FETCH NEXT
        .Select(p => new ProductReadDto(p.Id, p.Sku, p.Name, p.Price, p.Quantity,
        p.ReorderLevel, p.IsActive, p.Quantity <= p.ReorderLevel))
        .ToListAsync(ct); // exécution
        return new PagedResult<ProductReadDto>(items, query.Page, query.PageSize, total);
    }
    // Liste blanche : le client choisit parmi ces champs, jamais un nom de colonne libre.
    // Le tri secondaire par Id rend l'ordre stable d'une page à l'autre.
    private static IQueryable<Product> ApplySorting(IQueryable<Product> q, string? sort)
    => sort?.ToLowerInvariant() switch
    {
        "name" => q.OrderBy(p => p.Name).ThenBy(p => p.Id),
        "-name" => q.OrderByDescending(p => p.Name).ThenBy(p => p.Id),
        "price" => q.OrderBy(p => p.Price).ThenBy(p => p.Id),
        "-price" => q.OrderByDescending(p => p.Price).ThenBy(p => p.Id),
        "quantity" => q.OrderBy(p => p.Quantity).ThenBy(p => p.Id),
        "-quantity" => q.OrderByDescending(p => p.Quantity).ThenBy(p => p.Id),
        _ => q.OrderBy(p => p.Id)
    };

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
    public Task<List<StockMovement>> GetMovementsAsync(int productId, CancellationToken ct)
    => _db.StockMovements.AsNoTracking().Where(m => m.ProductId == productId).ToListAsync(ct);
    public void Add(Product product)
    => _db.Products.Add(product);
}