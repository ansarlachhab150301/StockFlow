using StockFlow.Application.DTOs;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using StockFlow.Domain.Exceptions;

namespace StockFlow.Application.Services;

public class CategoryService(
    ICategoryRepository categoryRepository,
    IUnitOfWork unitOfWork) : ICategoryService
{
    public async Task<IReadOnlyList<CategoryReadDto>> GetAllAsync(
        CancellationToken ct)
    {
        var categories = await categoryRepository.GetAllAsync(ct);

        return categories.Select(c => new CategoryReadDto
        {
            Id = c.Id,
            Name = c.Name
        }).ToList();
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
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var category = await categoryRepository.GetByIdAsync(id, ct);

        if (category is null)
            throw new NotFoundException("Catégorie", id);

        await categoryRepository.DeleteAsync(category, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }
}