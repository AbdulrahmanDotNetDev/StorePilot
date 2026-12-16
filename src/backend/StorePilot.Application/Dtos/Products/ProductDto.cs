namespace StorePilot.Application.Dtos.Products;

public sealed record ProductDto(
    int Id,
    string Name,
    decimal SalePrice,
    decimal PurchasePrice,
    int UnitId,
    string UnitName,
    int GroupId,
    string GroupName,
    DateTime CreatedAt,
    bool IsActive,
    string? Notes);
