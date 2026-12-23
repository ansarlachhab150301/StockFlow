using Microsoft.EntityFrameworkCore;
using StockFlow.Application.DTOs;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using StockFlow.Infrastructure.Persistence;

namespace StockFlow.Infrastructure.Repositories;

public class StockRepository(AppDbContext db) : IStockRepository
{
    public async Task<Product?> GetProductByIdAsync(
        int productId,
        CancellationToken ct)
    {
        return await db.Products
            .FirstOrDefaultAsync(p => p.Id == productId, ct);
    }

    public async Task<IReadOnlyList<MovementReadDto>> GetHistoryAsync(
        int productId,
        CancellationToken ct)
    {
        return await db.StockMovements
            .AsNoTracking()
            .Where(m => m.ProductId == productId)
            .OrderByDescending(m => m.Date)
            .Select(m => new MovementReadDto(
                m.Id,
                m.ProductId,
                m.Product.Name,
                m.Type,
                m.Quantity,
                m.Reason,
                m.UserId,
                m.Date
            ))
            .ToListAsync(ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        await db.SaveChangesAsync(ct);
    }
}