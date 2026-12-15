using Microsoft.AspNetCore.Mvc;
using StorePilot.Application.Common;
using StorePilot.Application.Dtos.Products;
using StorePilot.Application.Interfaces;

namespace StorePilot.Api.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController(
    IProductsService productsService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<ProductListItemDto>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] int? groupId,
        [FromQuery] bool? isActive,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await productsService.GetAllAsync(
            search,
            groupId,
            isActive,
            pageNumber,
            pageSize,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var product = await productsService.GetByIdAsync(
            id,
            cancellationToken);

        return Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create(
        [FromBody] CreateProductDto dto,
        CancellationToken cancellationToken)
    {
        var product = await productsService.CreateAsync(
            dto,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = product.Id },
            product);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProductDto>> Update(
        int id,
        [FromBody] UpdateProductDto dto,
        CancellationToken cancellationToken)
    {
        var product = await productsService.UpdateAsync(
            id,
            dto,
            cancellationToken);

        return Ok(product);
    }

    [HttpPut("{id:int}/status")]
    public async Task<ActionResult<ProductDto>> SetStatus(
        int id,
        [FromBody] SetProductStatusDto dto,
        CancellationToken cancellationToken)
    {
        var product = await productsService.SetStatusAsync(
            id,
            dto,
            cancellationToken);

        return Ok(product);
    }
}
