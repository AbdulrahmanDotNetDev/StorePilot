namespace StorePilot.Application.Dtos.Products;

public sealed record CreateProductDto(
    string Name,
    string? Code,
    decimal SalePrice,
    decimal PurchasePrice,
    decimal MinQuantity,
    int UnitId,
    int GroupId,
    string? Notes);
