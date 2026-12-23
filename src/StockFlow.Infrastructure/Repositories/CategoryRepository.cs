

using Microsoft.EntityFrameworkCore;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using StockFlow.Domain.Exceptions;
namespace StockFlow.Infrastructure.Repositories;
public class CategoryRepository(AppDbContext db) : ICategoryRepository
{
    public async Task<IReadOnlyList<Category>> GetAllAsync(
    CancellationToken ct)
    {
        return await db.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync(ct);
    }
    public async Task<Category?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await db.Categories.FindAsync(new object[] { id }, ct);
    }
    public async Task<Category?> GetByNameAsync(string name, CancellationToken ct)
    {
        return await db.Categories.FirstOrDefaultAsync(c => c.Name == name, ct);
    }
    public async Task AddAsync(Category category, CancellationToken ct)
    {
        await db.Categories.AddAsync(category, ct);
    }
    public async Task UpdateAsync(Category category, CancellationToken ct)
    {
        var existingCategory = await db.Categories.FindAsync(new object[] { category.Id }, ct);
        if (existingCategory == null)
            throw new NotFoundException("Catégorie", category.Id);
        existingCategory.Name = category.Name;
        await db.SaveChangesAsync(ct);
    }
    public async Task DeleteAsync(Category category, CancellationToken ct)
    {
        var existingCategory = await db.Categories.FindAsync(new object[] { category.Id }, ct);
        if (existingCategory == null)
            throw new NotFoundException("Catégorie", category.Id);
        db.Categories.Remove(existingCategory);
        await db.SaveChangesAsync(ct);
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken ct)
    {
        return await db.Categories.AnyAsync(c => c.Id == id, ct);
    }
}