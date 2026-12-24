using StockFlow.Domain.Entities;

namespace StockFlow.Application.DTOs;

public record MovementResultDto
{
    public int MovementId { get; init; }
    public int ProductId { get; init; }
    public MovementType Type { get; init; }
    public int Quantity { get; init; }
    public int PreviousStock { get; init; }
    public int NewStock { get; init; }
    public DateTime Date { get; init; }
}
