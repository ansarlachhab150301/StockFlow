using StockFlow.Application.DTOs;

namespace StockFlow.Application.Interfaces;

public interface ICategoryService
{
    Task<IReadOnlyList<CategoryReadDto>> GetAllAsync(
        CancellationToken ct);

    Task<CategoryReadDto> GetByIdAsync(
        int id,
        CancellationToken ct);

    Task<CategoryReadDto> CreateAsync(
        CategoryCreateDto dto,
        CancellationToken ct);

    Task UpdateAsync(
        int id,
        CategoryCreateDto dto,
        CancellationToken ct);

    Task DeleteAsync(
        int id,
        CancellationToken ct);
}