namespace StorePilot.Application.Dtos.People;

public sealed record PersonRoleDto(
    int Id,
    bool IsActive,
    DateTime CreatedAtUtc,
    string? Notes);
