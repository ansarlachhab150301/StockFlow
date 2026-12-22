using StockFlow.Domain.Entities;

namespace StockFlow.Application.DTOs;
public class StockMovementCreateDto
{
    public MovementType Type { get; set; }
    public int Quantity { get; set; }
    public string? Reason { get; set; }
}