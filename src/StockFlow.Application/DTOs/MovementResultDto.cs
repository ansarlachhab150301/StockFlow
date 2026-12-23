using StockFlow.Domain.Entities;

namespace StockFlow.Application.DTOs;

public record MovementResultDto(
    int MovementId,
    int ProductId,
    MovementType Type,
    int Quantity,
    int PreviousStock,
    int NewStock,
    DateTime Date
);