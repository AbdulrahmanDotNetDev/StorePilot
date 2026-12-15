using FluentValidation;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StorePilot.Application.Common;
using StorePilot.Application.Common.Normalizers;
using StorePilot.Application.Dtos.People;
using StorePilot.Application.Enums;
using StorePilot.Application.Exceptions;
using StorePilot.Application.Interfaces;
using StorePilot.Domain.Entities;
using StorePilot.Infrastructure.Data;

namespace StorePilot.Infrastructure.Services;

public sealed class PeopleService(
    StorePilotDbContext dbContext,
    ILogger<PeopleService> logger,
    IValidator<CreatePersonDto> createPersonValidator,
    IValidator<UpdatePersonDto> updatePersonValidator)
    : IPeopleService
{
    public async Task<PagedResult<PersonListItemDto>> GetAllAsync(
        string? search,
        PersonRoleFilter roleFilter,
        bool? isRoleActive,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(roleFilter))
            throw new BusinessRuleException("Invalid person role filter.");

        var query = dbContext.People
            .AsNoTracking()
            .Include(person => person.Customer)
            .Include(person => person.Supplier)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var nameTerm = DataNormalizer.NormalizeName(search);
            var phoneTerm = PersonDataNormalizer.NormalizePhone(search);

            query = query.Where(person =>
                person.Name.Contains(nameTerm) ||
                (phoneTerm != null && person.Phone != null && person.Phone.Contains(phoneTerm)));
        }

        query = roleFilter switch
        {
            PersonRoleFilter.Customers => query.Where(person => person.Customer != null),
            PersonRoleFilter.Suppliers => query.Where(person => person.Supplier != null),
            _ => query
        };

        if (isRoleActive.HasValue)
        {
            query = roleFilter switch
            {
                PersonRoleFilter.Customers =>
                    query.Where(person =>
                        person.Customer != null && person.Customer.IsActive == isRoleActive.Value),
                PersonRoleFilter.Suppliers =>
                    query.Where(person =>
                        person.Supplier != null && person.Supplier.IsActive == isRoleActive.Value),
                _ => query.Where(person =>
                    (person.Customer != null && person.Customer.IsActive == isRoleActive.Value) ||
                    (person.Supplier != null && person.Supplier.IsActive == isRoleActive.Value))
            };
        }

        if (pageNumber < 1)
            throw new BusinessRuleException(
                "Page number must be greater than zero.");

        if (pageSize is < 1 or > 200)
            throw new BusinessRuleException(
                "Page size must be between 1 and 200.");

        var totalCount = await query.CountAsync(cancellationToken);

        var skip = (long)(pageNumber - 1) * pageSize;

        if (skip >= totalCount)
        {
            return new PagedResult<PersonListItemDto>(
                [],
                pageNumber,
                pageSize,
                totalCount);
        }

        var items = await query
            .OrderByDescending(person => person.Id)
            .Skip((int)skip)
            .Take(pageSize)
            .Select(person => new PersonListItemDto(
                person.Id,
                person.Name,
                person.Phone,
                person.Customer == null
                    ? null
                    : new PersonRoleSummaryDto(person.Customer.IsActive),
                person.Supplier == null
                    ? null
                    : new PersonRoleSummaryDto(person.Supplier.IsActive)))
            .ToListAsync(cancellationToken);

        return new PagedResult<PersonListItemDto>(
            items,
            pageNumber,
            pageSize,
            totalCount);
    }

    public async Task<PersonDto> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var person = await GetPersonQuery(tracking: false)
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (person is null)
            throw new NotFoundException(nameof(Person), id);

        return ToDto(person);
    }

    public async Task<PersonDto> CreateAsync(CreatePersonDto dto, 
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        await createPersonValidator.ValidateAndThrowAsync(dto, cancellationToken);

        var person = new Person
        {
            Name = DataNormalizer.NormalizeName(dto.Name),
            Phone = PersonDataNormalizer.NormalizePhone(dto.Phone),
            Address = DataNormalizer.NormalizeOptionalText(dto.Address),
            Notes = DataNormalizer.NormalizeOptionalText(dto.Notes)
        };

        if (dto.IsCustomer)
            person.Customer = new Customer();

        if (dto.IsSupplier)
            person.Supplier = new Supplier();

        dbContext.People.Add(person);

        await SaveChangesAsync(cancellationToken);

        logger.LogInformation("Created new person with ID {PersonId}.", person.Id);

        return ToDto(person);
    }

    public async Task<PersonDto> UpdateAsync(
        int id,
        UpdatePersonDto dto,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var person = await GetPersonQuery(tracking: true)
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (person is null)
            throw new NotFoundException(nameof(Person), id);

        await updatePersonValidator.ValidateAndThrowAsync(dto, cancellationToken);

        person.Name = DataNormalizer.NormalizeName(dto.Name);
        person.Phone = PersonDataNormalizer.NormalizePhone(dto.Phone);
        person.Address = DataNormalizer.NormalizeOptionalText(dto.Address);
        person.Notes = DataNormalizer.NormalizeOptionalText(dto.Notes);

        await SaveChangesAsync(cancellationToken);

        logger.LogInformation("Updated person with ID {PersonId}.", person.Id);

        return ToDto(person);
    }

    public async Task<PersonDto> SetRolesAsync(
        int personId,
        SetPersonRolesDto dto,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var person = await GetPersonQuery(tracking: true)
            .SingleOrDefaultAsync(item => item.Id == personId, cancellationToken);

        if (person is null)
            throw new NotFoundException(nameof(Person), personId);

        if (dto.IsCustomer)
        {
            person.Customer ??= new Customer();
            person.Customer.IsActive = true;
        }
        else if (person.Customer is not null)
            person.Customer.IsActive = false;

        if (dto.IsSupplier)
        {
            person.Supplier ??= new Supplier();
            person.Supplier.IsActive = true;
        }
        else if (person.Supplier is not null)
            person.Supplier.IsActive = false;

        await SaveChangesAsync(cancellationToken);

        logger.LogInformation("Updated roles for person with ID {PersonId}.", person.Id);

        return ToDto(person);
    }

    private IQueryable<Person> GetPersonQuery(bool tracking)
    {
        var query = dbContext.People
            .Include(person => person.Customer)
            .Include(person => person.Supplier);

        return tracking ? query : query.AsNoTracking();
    }

    private async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) 
        when (TryGetPersonUniqueConstraintConflict(exception, out var conflictMessage))
        {
            throw new ConflictException(conflictMessage);
        }
    }

    private static bool TryGetPersonUniqueConstraintConflict(
        DbUpdateException exception, 
        out string message)
    {
        message = string.Empty;

        var sqliteException = FindSqliteException(exception);

        if (sqliteException is null || 
            sqliteException.SqliteErrorCode != 19 || 
            sqliteException.SqliteExtendedErrorCode != 2067)
        {
            return false;
        }

        if (sqliteException.Message.Contains("People.Name", StringComparison.OrdinalIgnoreCase))
        {
            message = "A person with this name already exists.";
            return true;
        }

        if (sqliteException.Message.Contains("People.Phone", StringComparison.OrdinalIgnoreCase))
        {
            message = "A person with this phone number already exists.";
            return true;
        }

        return false;
    }

    private static SqliteException? FindSqliteException(Exception exception)
    {
        for (var current = exception; current is not null; current = current.InnerException!)
        {
            if (current is SqliteException sqliteException)
                return sqliteException;
        }

        return null;
    }

    private static PersonDto ToDto(Person person)
    {
        return new PersonDto(
            person.Id,
            person.Name,
            person.Phone,
            person.Address,
            person.CreatedAtUtc,
            person.Notes,
            person.Customer is null
                ? null
                : new PersonRoleDto(
                    person.Customer.IsActive,
                    person.Customer.CreatedAtUtc),
            person.Supplier is null
                ? null
                : new PersonRoleDto(
                    person.Supplier.IsActive,
                    person.Supplier.CreatedAtUtc));
    }
}
