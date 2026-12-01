using FluentValidation;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StorePilot.Application.Common;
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
    IValidator<UpdatePersonDto> updatePersonValidator,
    IValidator<UpdatePersonRoleDto> updatePersonRoleValidator,
    IValidator<AddPersonRoleDto> addPersonRoleValidator)
    : IPeopleService
{
    public async Task<PagedResult<PersonDto>> GetAllAsync(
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
            var nameTerm = PersonDataNormalizer.NormalizeName(search);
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

        if (pageSize is < 1)
            throw new BusinessRuleException(
                "Page size must be between 1 and 100.");

        var totalCount = await query.CountAsync(cancellationToken);

        var people = await query
            .OrderByDescending(person => person.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var items = people.Select(ToDto).ToList();

        return new PagedResult<PersonDto>(
            items,
            pageNumber,
            pageSize,
            totalCount);
    }

    public async Task<PersonDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var person = await GetPersonQuery(tracking: false)
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        return person is null ? null : ToDto(person);
    }

    public async Task<PersonDto> CreateAsync(CreatePersonDto dto, 
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        await createPersonValidator.ValidateAndThrowAsync(dto, cancellationToken);

        var person = new Person
        {
            Name = PersonDataNormalizer.NormalizeName(dto.Name),
            Phone = PersonDataNormalizer.NormalizePhone(dto.Phone),
            Address = PersonDataNormalizer.NormalizeOptionalText(dto.Address),
            Notes = PersonDataNormalizer.NormalizeOptionalText(dto.Notes)
        };

        dbContext.People.Add(person);

        await SaveChangesAsync(cancellationToken);

        logger.LogInformation("Created new person with ID {PersonId}.", person.Id);

        return ToDto(person);
    }

    public async Task<PersonDto?> UpdateAsync(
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

        person.Name = PersonDataNormalizer.NormalizeName(dto.Name);
        person.Phone = PersonDataNormalizer.NormalizePhone(dto.Phone);
        person.Address = PersonDataNormalizer.NormalizeOptionalText(dto.Address);
        person.Notes = PersonDataNormalizer.NormalizeOptionalText(dto.Notes);

        await SaveChangesAsync(cancellationToken);

        logger.LogInformation("Updated person with ID {PersonId}.", person.Id);

        return ToDto(person);
    }

    public async Task<PersonDto?> AddCustomerRoleAsync(
        int personId,
        AddPersonRoleDto dto,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var person = await GetPersonQuery(tracking: true)
            .SingleOrDefaultAsync(item => item.Id == personId, cancellationToken);

        if (person is null)
            throw new NotFoundException(nameof(Person), personId);

        await addPersonRoleValidator.ValidateAndThrowAsync(dto, cancellationToken);

        if (person.Customer is not null)
            throw new ConflictException(
                "This person already has a customer role. Update its status instead.");

        person.Customer = new Customer 
        { 
            Notes = PersonDataNormalizer.NormalizeOptionalText(dto.Notes)
        };

        await SaveChangesAsync(cancellationToken);

        logger.LogInformation("Added customer role to person with ID {PersonId}.", person.Id);

        return ToDto(person);
    }

    public async Task<PersonDto?> AddSupplierRoleAsync(
        int personId,
        AddPersonRoleDto dto,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var person = await GetPersonQuery(tracking: true)
            .SingleOrDefaultAsync(item => item.Id == personId, cancellationToken);

        if(person is null)
            throw new NotFoundException(nameof(Person), personId);

        await addPersonRoleValidator.ValidateAndThrowAsync(dto, cancellationToken);

        if (person.Supplier is not null)
            throw new ConflictException(
                "This person already has a supplier role. Update its status instead.");

        person.Supplier = new Supplier
        {
            Notes = PersonDataNormalizer.NormalizeOptionalText(dto.Notes) 
        };

        await SaveChangesAsync(cancellationToken);

        logger.LogInformation("Added supplier role to person with ID {PersonId}.", person.Id);

        return ToDto(person);
    }

    public async Task<PersonDto?> UpdateCustomerRoleAsync(
        int personId,
        UpdatePersonRoleDto dto,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var person = await GetPersonQuery(tracking: true)
            .SingleOrDefaultAsync(item => item.Id == personId, cancellationToken);

        if (person is null)
            throw new NotFoundException(nameof(Person), personId);

        await updatePersonRoleValidator.ValidateAndThrowAsync(dto, cancellationToken);

        if (person.Customer is null)
            throw new NotFoundException(nameof(Customer), personId);

        person.Customer.IsActive = dto.IsActive;
        person.Customer.Notes = PersonDataNormalizer.NormalizeOptionalText(dto.Notes);

        await SaveChangesAsync(cancellationToken);

        logger.LogInformation("Updated customer role for person with ID {PersonId}.", person.Id);

        return ToDto(person);
    }

    public async Task<PersonDto?> UpdateSupplierRoleAsync(
        int personId,
        UpdatePersonRoleDto dto,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var person = await GetPersonQuery(tracking: true)
            .SingleOrDefaultAsync(item => item.Id == personId, cancellationToken);

        if (person is null)
            throw new NotFoundException(nameof(Person), personId);

        await updatePersonRoleValidator.ValidateAndThrowAsync(dto, cancellationToken);

        if (person.Supplier is null)
            throw new NotFoundException(nameof(Supplier), personId);

        person.Supplier.IsActive = dto.IsActive;
        person.Supplier.Notes = PersonDataNormalizer.NormalizeOptionalText(dto.Notes);

        await SaveChangesAsync(cancellationToken);

        logger.LogInformation("Updated supplier role for person with ID {PersonId}.",
            person.Id);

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
                    person.Customer.Id,
                    person.Customer.IsActive,
                    person.Customer.CreatedAtUtc,
                    person.Customer.Notes),
            person.Supplier is null
                ? null
                : new PersonRoleDto(
                    person.Supplier.Id,
                    person.Supplier.IsActive,
                    person.Supplier.CreatedAtUtc,
                    person.Supplier.Notes));
    }
}
