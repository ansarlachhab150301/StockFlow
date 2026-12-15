using StockFlow.Api.Models;
namespace StockFlow.Api.DTOs ;
public static class ProductMappings
{
public static ProductReadDto ToReadDto(this Product p) =>
new(p.Id, p.Sku, p.Name, p.Price, p.Quantity, p.ReorderLevel, p.IsActive, IsLowStock: p.Quantity <= p.ReorderLevel);

}