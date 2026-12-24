using StockFlow.Application.DTOs;
using StockFlow.Domain.Entities;

namespace StockFlow.Application.Interfaces;

public interface IStockRepository
{
    Task<Product?> GetProductByIdAsync(
        int productId,
        CancellationToken ct);

    Task<IReadOnlyList<MovementReadDto>> GetHistoryAsync(
        int productId,
        CancellationToken ct);

    Task SaveChangesAsync(CancellationToken ct);
}