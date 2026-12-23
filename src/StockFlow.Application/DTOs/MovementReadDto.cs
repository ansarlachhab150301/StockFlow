using StockFlow.Domain.Entities;

namespace StockFlow.Application.DTOs;

public record MovementReadDto(
    int Id,
    int ProductId,
    string ProductName,
    MovementType Type,
    int Quantity,
    string? Reason,
    int? UserId,
    DateTime Date
);