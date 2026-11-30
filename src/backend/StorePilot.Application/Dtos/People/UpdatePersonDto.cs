namespace StorePilot.Application.Dtos.People;

public sealed record UpdatePersonDto(
    string Name,
    string? Phone,
    string? Address,
    string? Notes);
