using AutoMapper;
using Microsoft.Extensions.Caching.Memory;

namespace StockFlow.Application.Services;

public class CategoryService(
    ICategoryRepository categoryRepository,
    IUnitOfWork unitOfWork, IMapper mapper, IMemoryCache cache) : ICategoryService
{
    private const string CacheKey = "categories:all";
    public async Task<IReadOnlyList<CategoryReadDto>> GetAllAsync(CancellationToken ct)
    {
        if (cache.TryGetValue(CacheKey, out IReadOnlyList<CategoryReadDto>? cached) && cached is not null)
            return cached; // aucune requête SQL
        var list = mapper.Map<List<CategoryReadDto>>(await categoryRepository.GetAllAsync(ct));
        cache.Set(CacheKey, (IReadOnlyList<CategoryReadDto>)list, TimeSpan.FromMinutes(10));
        return list;
    }

    public async Task<CategoryReadDto> GetByIdAsync(
        int id,
        CancellationToken ct)
    {
        var category = await categoryRepository.GetByIdAsync(id, ct);

        if (category is null)
            throw new NotFoundException("Catégorie", id);

        return new CategoryReadDto
        {
            Id = category.Id,
            Name = category.Name
        };
    }

    public async Task<CategoryReadDto> CreateAsync(
        CategoryCreateDto dto,
        CancellationToken ct)
    {
        var name = dto.Name.Trim();

        var existing = await categoryRepository.GetByNameAsync(name, ct);

        if (existing is not null)
            throw new BusinessRuleException("Cette catégorie existe déjà.");

        var category = new Category
        {
            Name = name
        };

        await categoryRepository.AddAsync(category, ct);
        await unitOfWork.SaveChangesAsync(ct);
        cache.Remove(CacheKey);

        return new CategoryReadDto
        {
            Id = category.Id,
            Name = category.Name
        };
    }

    public async Task UpdateAsync(
        int id,
        CategoryCreateDto dto,
        CancellationToken ct)
    {
        var category = await categoryRepository.GetByIdAsync(id, ct);

        if (category is null)
            throw new NotFoundException("Catégorie", id);

        var name = dto.Name.Trim();

        var existing = await categoryRepository.GetByNameAsync(name, ct);

        if (existing is not null && existing.Id != id)
            throw new BusinessRuleException("Cette catégorie existe déjà.");

        category.Name = name;

        await categoryRepository.UpdateAsync(category, ct);
        await unitOfWork.SaveChangesAsync(ct);
        cache.Remove(CacheKey);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var category = await categoryRepository.GetByIdAsync(id, ct);

        if (category is null)
            throw new NotFoundException("Catégorie", id);

        await categoryRepository.DeleteAsync(category, ct);
        await unitOfWork.SaveChangesAsync(ct);
        cache.Remove(CacheKey);
    }
}