namespace StorePilot.Application.Dtos.Products;

public sealed record ProductListItemDto(
    int Id,
    string Name,
    decimal SalePrice,
    decimal CurrentQuantity,
    int UnitId,
    string UnitName,
    int GroupId,
    string GroupName,
    bool IsActive);
