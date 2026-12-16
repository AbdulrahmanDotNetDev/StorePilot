namespace StorePilot.Application.Dtos.Products;

public sealed record CreateProductDto(
    string Name,
    decimal SalePrice,
    decimal PurchasePrice,
    int UnitId,
    int GroupId,
    string? Notes);
