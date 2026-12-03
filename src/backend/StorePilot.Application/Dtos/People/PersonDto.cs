namespace StorePilot.Application.Dtos.People;

public sealed record PersonDto(
    int Id,
    string Name,
    string? Phone,
    string? Address,
    DateTime CreatedAtUtc,
    string? Notes,
    PersonRoleDto? Customer,
    PersonRoleDto? Supplier);
