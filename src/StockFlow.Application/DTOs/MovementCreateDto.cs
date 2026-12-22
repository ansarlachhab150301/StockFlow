using System.ComponentModel.DataAnnotations;
using StockFlow.Domain.Entities;

namespace StockFlow.Application.DTOs;

public record MovementCreateDto
{
    [EnumDataType(typeof(MovementType))]
    public MovementType Type { get; init; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; init; }

    [StringLength(500)]
    public string? Reason { get; init; }
}