using StockFlow.Application.DTOs;

namespace StockFlow.Application.Interfaces;

public interface IProductService
{
    Task<PagedResult<ProductReadDto>> GetPagedAsync(ProductQuery query, CancellationToken ct); // nouveau
    Task<ProductDetailsDto> GetDetailsAsync(int id, CancellationToken ct);
    Task<List<ProductReadDto>> GetLowStockAsync(CancellationToken ct);
    Task<ProductReadDto> CreateAsync(ProductCreateDto dto, CancellationToken ct);
    Task UpdateAsync(int id, ProductUpdateDto dto, CancellationToken ct);
    Task DeleteAsync(int id, CancellationToken ct);
    Task<int> RecordMovementAsync(int productId, MovementCreateDto dto, int? userId, CancellationToken ct);
}
