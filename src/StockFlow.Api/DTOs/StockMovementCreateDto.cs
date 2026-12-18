using StockFlow.Api.Models;

namespace StockFlow.Api.DTOs;
public class StockMovementCreateDto
{
    public MovementType Type { get; set; }
    public int Quantity { get; set; }
    public string? Reason { get; set; }
}