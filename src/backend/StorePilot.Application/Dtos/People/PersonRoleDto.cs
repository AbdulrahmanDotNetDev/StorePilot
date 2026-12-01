namespace StorePilot.Application.Dtos.People;

public sealed record PersonRoleDto(
    bool IsActive,
    DateTime CreatedAtUtc);
