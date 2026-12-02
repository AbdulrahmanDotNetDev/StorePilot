using StorePilot.Application.Common;
using StorePilot.Application.Dtos.People;
using StorePilot.Application.Enums;

namespace StorePilot.Application.Interfaces;

public interface IPeopleService
{
    Task<PagedResult<PersonListItemDto>> GetAllAsync(
        string? search,
        PersonRoleFilter roleFilter,
        bool? isRoleActive,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    Task<PersonDto> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<PersonDto> CreateAsync(
        CreatePersonDto dto,
        CancellationToken cancellationToken = default);

    Task<PersonDto> UpdateAsync(
        int id,
        UpdatePersonDto dto,
        CancellationToken cancellationToken = default);

    Task<PersonDto> SetRolesAsync(
        int personId,
        SetPersonRolesDto dto,
        CancellationToken cancellationToken = default);
}
