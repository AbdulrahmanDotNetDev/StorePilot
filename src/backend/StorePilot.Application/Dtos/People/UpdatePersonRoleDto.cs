namespace StorePilot.Application.Dtos.People;

public sealed record UpdatePersonRoleDto(
    bool IsActive,
    string? Notes);
