
using AutoMapper;
using StockFlow.Application.DTOs;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using StockFlow.Domain.Exceptions;
namespace StockFlow.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository products;
    private readonly ICategoryRepository categories;
    private readonly IMapper mapper;
    private readonly IUnitOfWork uow;

    public ProductService(IProductRepository products, ICategoryRepository categories, IMapper mapper, IUnitOfWork uow)
    {
        this.products = products;
        this.categories = categories;
        this.mapper = mapper;
        this.uow = uow;
    }

    public async Task<List<ProductReadDto>> GetAllAsync(CancellationToken ct)
    {
        var list = await products.GetAllAsync(ct);
        return list.Select(p => p.ToReadDto()).ToList();
    }

    public async Task<ProductDetailsDto> GetDetailsAsync(int id, CancellationToken ct)
    {
        var p = await products.GetDetailsAsync(id, ct)
        ?? throw new NotFoundException("Produit", id);
        return mapper.Map<ProductDetailsDto>(p);
    }

    public async Task<List<ProductReadDto>> GetLowStockAsync(CancellationToken ct)
    {
        var list = await products.GetLowStockAsync(ct);
        return list.Select(p => p.ToReadDto()).ToList();
    }

    public async Task UpdateAsync(int id, ProductUpdateDto dto, CancellationToken ct)
    {
        var p = await products.GetByIdAsync(id, ct)
        ?? throw new NotFoundException("Produit", id);
        if (!await categories.ExistsAsync(dto.CategoryId, ct))
            throw new NotFoundException("Catégorie", dto.CategoryId);
        mapper.Map(dto, p);
        await uow.SaveChangesAsync(ct);
    }


    public async Task<ProductReadDto> CreateAsync(ProductCreateDto dto, CancellationToken ct)
    {
        if (await products.SkuExistsAsync(dto.Sku, ct))
            throw new ConflictException($"Le SKU {dto.Sku} existe déjà");
        if (!await categories.ExistsAsync(dto.CategoryId, ct))
            throw new NotFoundException("Catégorie", dto.CategoryId);
        var product = mapper.Map<Product>(dto);
        products.Add(product);
        await uow.SaveChangesAsync(ct);
        return mapper.Map<ProductReadDto>(product);
    }
    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var product = await products.GetByIdAsync(id, ct);

        if (product is null)
            throw new NotFoundException("Produit", id);

        await products.DeleteAsync(product, ct);
        await uow.SaveChangesAsync(ct);
    }
    public async Task<int> RecordMovementAsync(int productId,
    MovementCreateDto dto, int? userId, CancellationToken ct)
    {
        var p = await products.GetByIdAsync(productId, ct)
        ?? throw new NotFoundException("Produit", productId);
        p.ApplyMovement(dto.Type, dto.Quantity, dto.Reason, userId);
        await uow.SaveChangesAsync(ct);
        return p.Quantity;
    }
}