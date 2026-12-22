namespace StockFlow.Application.DTOs;
public record ProductDetailsDto
{
    public int Id { get; init; }
    public string Sku { get; init; } = null!;
    public string Name { get; init; } = null!;
    public decimal Price { get; init; }
    public int Quantity { get; init; }
    public int ReorderLevel { get; init; }
    public bool IsActive { get; init; }
    public string CategoryName { get; init; } = null!;
}