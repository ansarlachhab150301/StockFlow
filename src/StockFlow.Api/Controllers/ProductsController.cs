using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockFlow.Api.DTOs;
using StockFlow.Api.Models;
namespace StockFlow.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class ProductsController(AppDbContext db) : ControllerBase
{

    /// <summary>Liste des produits, filtrables par nom et sku.</summary>
    /// <param name="search"></param>
    /// <param name="activeOnly"></param>
    /// <returns></returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductReadDto>>> GetAll()
    {
        var items = await db.Products.AsNoTracking()
        .OrderBy(p => p.Name).ToListAsync();
        return Ok(items.Select(p => p.ToReadDto()));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductReadDto>> GetById(int id)
    {
        var p = await db.Products.FindAsync(id);
        if (p is null) return NotFound();

        return Ok(p.ToReadDto());
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ProductUpdateDto dto)
    {
        var p = await db.Products.FindAsync(id); // entité suivie
        if (p is null) return NotFound();
        p.Name = dto.Name; p.Price = dto.Price; p.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(); // UPDATE ciblé
        return Ok(new
        {
            message = $"Produit {p.Name} mis à jour avec succès.",
            product = p.ToReadDto()
        });
    }
    [HttpPost]
    public async Task<IActionResult> Create(ProductCreateDto dto)
    {
        var p = new Product
        {
            Sku = dto.Sku,
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            Quantity = dto.Quantity,
            Barcode = dto.Barcode
        };
        db.Products.Add(p); // entité suivie
        await db.SaveChangesAsync(); // INSERT
        return CreatedAtAction(nameof(GetById), new { id = p.Id }, p.ToReadDto());
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var p = await db.Products.FindAsync(id);
        if (p is null) return NotFound();

        db.Products.Remove(p);
        await db.SaveChangesAsync();
        return Ok(new
        {
            message = $"Produit {p.Name} supprimé avec succès."
        });
    }

    [HttpPost("{productId:int}/movements")]
    public async Task<IActionResult> movementStock(int productId, ProductCreateDto dto)
    {
        if (dto.Quantity <= 0)
        {
            return Problem(statusCode: 422, title: "Quantité invalide");
        }
        var p = await db.Products.FindAsync(productId); // entité suivie
        if (p is null) return NotFound();
        p.Quantity += dto.Quantity;
        p.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(); // UPDATE ciblé
        return Ok(new
        {
            message = "Mouvement de stock enregistré avec succès",
            product = p.ToReadDto()
        });
    }

}