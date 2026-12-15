
namespace StockFlow.Api.DTOs;
public record ProductUpdateDto : ProductCreateDto
{
    public bool IsActive { get; set; } = true;
    public int ReorderLevel { get; set; } = 0 ;
    
}