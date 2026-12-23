using StockFlow.Application.DTOs;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;

namespace StockFlow.Application.Services;

public class StockService(IStockRepository repository) : IStockService
{
    public async Task<MovementResultDto> RecordMovementAsync(
        int productId,
        MovementCreateDto dto,
        int userId,
        CancellationToken ct)
    {
        var product = await repository.GetProductByIdAsync(productId, ct)
            ?? throw new KeyNotFoundException("Produit introuvable.");

        var previousStock = product.Quantity;

        var movement = product.ApplyMovement(
            dto.Type,
            dto.Quantity,
            dto.Reason,
            userId
        );

        await repository.SaveChangesAsync(ct);

        return new MovementResultDto(
            movement.Id,
            product.Id,
            movement.Type,
            movement.Quantity,
            previousStock,
            product.Quantity,
            movement.Date
        );
    }

    public async Task<IReadOnlyList<MovementReadDto>> GetHistoryAsync(
        int productId,
        CancellationToken ct)
    {
        var product = await repository.GetProductByIdAsync(productId, ct)
            ?? throw new KeyNotFoundException("Produit introuvable.");

        return await repository.GetHistoryAsync(productId, ct);
    }
}