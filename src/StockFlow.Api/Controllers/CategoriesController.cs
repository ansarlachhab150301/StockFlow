using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockFlow.Api.Security;
using StockFlow.Application.DTOs;
using StockFlow.Application.Interfaces;

namespace StockFlow.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/categories")]
[Authorize]
public class CategoriesController(
    ICategoryService categoryService) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CategoryReadDto>>> GetAll(
        CancellationToken ct)
    {
        return Ok(await categoryService.GetAllAsync(ct));
    }

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoryReadDto>> GetById(
        int id,
        CancellationToken ct)
    {
        return Ok(await categoryService.GetByIdAsync(id, ct));
    }

    [Authorize(Policy = Policies.CanManageCatalog)]
    [HttpPost]
    public async Task<ActionResult<CategoryReadDto>> Create(
        CategoryCreateDto dto,
        CancellationToken ct)
    {
        var result = await categoryService.CreateAsync(dto, ct);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id, version = "1.0" },
            result);
    }

    [Authorize(Policy = Policies.CanManageCatalog)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        CategoryCreateDto dto,
        CancellationToken ct)
    {
        await categoryService.UpdateAsync(id, dto, ct);

        return NoContent();
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken ct)
    {
        await categoryService.DeleteAsync(id, ct);

        return NoContent();
    }
}
