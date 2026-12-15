namespace StorePilot.Application.Dtos.Products;

public sealed record ProductDto(
    int Id,
    string Name,
    string? Code,
    decimal SalePrice,
    decimal PurchasePrice,
    decimal MinQuantity,
    decimal CurrentQuantity,
    int UnitId,
    string UnitName,
    int GroupId,
    string GroupName,
    DateTime CreatedAt,
    bool IsActive,
    string? Notes);
