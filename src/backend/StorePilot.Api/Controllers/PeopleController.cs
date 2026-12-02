using Microsoft.AspNetCore.Mvc;
using StorePilot.Application.Common;
using StorePilot.Application.Dtos.People;
using StorePilot.Application.Enums;
using StorePilot.Application.Interfaces;

namespace StorePilot.Api.Controllers;

[ApiController]
[Route("api/people")]
public sealed class PeopleController(IPeopleService peopleService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<PersonListItemDto>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] PersonRoleFilter roleFilter = PersonRoleFilter.All,
        [FromQuery] bool? isRoleActive = null,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await peopleService.GetAllAsync(
            search,
            roleFilter,
            isRoleActive,
            pageNumber,
            pageSize,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PersonDto>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var person = await peopleService.GetByIdAsync(
            id,
            cancellationToken);

        return Ok(person);
    }

    [HttpPost]
    public async Task<ActionResult<PersonDto>> Create(
        [FromBody] CreatePersonDto dto,
        CancellationToken cancellationToken)
    {
        var person = await peopleService.CreateAsync(
            dto,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = person.Id },
            person);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<PersonDto>> Update(
        int id,
        [FromBody] UpdatePersonDto dto,
        CancellationToken cancellationToken)
    {
        var person = await peopleService.UpdateAsync(
            id,
            dto,
            cancellationToken);

        return Ok(person);
    }

    [HttpPut("{id:int}/roles")]
    public async Task<ActionResult<PersonDto>> SetRoles(
        int id,
        [FromBody] SetPersonRolesDto dto,
        CancellationToken cancellationToken)
    {
        var person = await peopleService.SetRolesAsync(
            id,
            dto,
            cancellationToken);

        return Ok(person);
    }
}
