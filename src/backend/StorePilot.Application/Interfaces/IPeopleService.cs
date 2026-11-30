using StorePilot.Application.Dtos.People;
using StorePilot.Application.Enums;

namespace StorePilot.Application.Interfaces;

public interface IPeopleService
{
    Task<IReadOnlyList<PersonDto>> GetAllAsync(
        string? search,
        PersonRoleFilter roleFilter,
        bool? isRoleActive,
        CancellationToken cancellationToken = default);

    Task<PersonDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<PersonDto> CreateAsync(
        CreatePersonDto dto,
        CancellationToken cancellationToken = default);

    Task<PersonDto?> UpdateAsync(
        int id,
        UpdatePersonDto dto,
        CancellationToken cancellationToken = default);

    Task<PersonDto?> AddCustomerRoleAsync(
        int personId,
        string? notes,
        CancellationToken cancellationToken = default);

    Task<PersonDto?> AddSupplierRoleAsync(
        int personId,
        string? notes,
        CancellationToken cancellationToken = default);

    Task<PersonDto?> UpdateCustomerRoleAsync(
        int personId,
        UpdatePersonRoleDto dto,
        CancellationToken cancellationToken = default);

    Task<PersonDto?> UpdateSupplierRoleAsync(
        int personId,
        UpdatePersonRoleDto dto,
        CancellationToken cancellationToken = default);
}
