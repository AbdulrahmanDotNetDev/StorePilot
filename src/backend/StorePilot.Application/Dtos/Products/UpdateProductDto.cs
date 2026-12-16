namespace StorePilot.Application.Dtos.Products;

public sealed record UpdateProductDto(
    string Name,
    string? Code,
    decimal SalePrice,
    decimal PurchasePrice,
    int GroupId,
    string? Notes);
