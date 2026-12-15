namespace StorePilot.Application.Dtos.Products;

public sealed record UpdateProductDto(
    string Name,
    string? Code,
    decimal SalePrice,
    decimal PurchasePrice,
    decimal MinQuantity,
    int GroupId,
    string? Notes);
