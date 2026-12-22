using StockFlow.Domain.Entities;
namespace StockFlow.Application.DTOs ;
public static class ProductMappings
{
public static ProductReadDto ToReadDto(this Product p) =>
new(p.Id, p.Sku, p.Name, p.Price, p.Quantity, p.ReorderLevel, p.IsActive, IsLowStock: p.Quantity <= p.ReorderLevel);

}