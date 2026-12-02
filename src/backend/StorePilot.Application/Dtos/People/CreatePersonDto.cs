
namespace StorePilot.Application.Dtos.People;

public sealed record CreatePersonDto(
    string Name,
    string? Phone,
    string? Address,
    string? Notes,
    bool IsCustomer = false,
    bool IsSupplier = false);
