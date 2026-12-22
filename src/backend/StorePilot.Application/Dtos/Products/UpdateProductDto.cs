namespace StorePilot.Application.Dtos.Products;

public sealed record UpdateProductDto(
    string Name,
    decimal SalePrice,
    int GroupId,
    string? Notes);
