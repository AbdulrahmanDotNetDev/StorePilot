namespace StorePilot.Application.Dtos.People;

public sealed record SetPersonRolesDto(
    bool IsCustomer,
    bool IsSupplier);
