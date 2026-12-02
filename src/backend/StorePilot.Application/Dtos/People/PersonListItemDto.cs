namespace StorePilot.Application.Dtos.People;

public sealed record PersonListItemDto(
    int Id,
    string Name,
    string? Phone,
    PersonRoleSummaryDto? Customer,
    PersonRoleSummaryDto? Supplier);
