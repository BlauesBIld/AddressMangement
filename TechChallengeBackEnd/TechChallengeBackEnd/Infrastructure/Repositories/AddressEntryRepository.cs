using Microsoft.EntityFrameworkCore;
using TechChallengeBackEnd.Common;
using TechChallengeBackEnd.Contracts.Responses;
using TechChallengeBackEnd.Domain;
using TechChallengeBackEnd.Infrastructure.Data;
using TechChallengeBackEnd.Interfaces.Repositories;

namespace TechChallengeBackEnd.Infrastructure.Repositories;

public sealed class AddressEntryRepository : IAddressEntryRepository
{
    private readonly AppDbContext _dbContext;

    public AddressEntryRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<AddressEntry?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.AddressEntries
            .Include(x => x.Person)
            .Include(x => x.City)
            .ThenInclude(x => x.Country)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<AddressEntry> CreateAsync(AddressEntry addressEntry, CancellationToken cancellationToken = default)
    {
        _dbContext.AddressEntries.Add(addressEntry);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return addressEntry;
    }

    public async Task UpdateAsync(AddressEntry addressEntry, CancellationToken cancellationToken = default)
    {
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var addressEntry = await _dbContext.AddressEntries
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (addressEntry is null)
        {
            return false;
        }

        _dbContext.AddressEntries.Remove(addressEntry);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<(IReadOnlyList<AddressEntryResponse> Items, int TotalCount)> GetPagedAsync(
        string? firstName,
        string? lastName,
        string? street,
        string? city,
        string? country,
        string? sortBy,
        string? sortDirection,
        string[]? columns,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.AddressEntries
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(firstName))
        {
            var pattern = $"%{firstName.Trim()}%";
            query = query.Where(x => EF.Functions.ILike(x.Person.FirstName, pattern));
        }

        if (!string.IsNullOrWhiteSpace(lastName))
        {
            var pattern = $"%{lastName.Trim()}%";
            query = query.Where(x => EF.Functions.ILike(x.Person.LastName, pattern));
        }

        if (!string.IsNullOrWhiteSpace(street))
        {
            var pattern = $"%{street.Trim()}%";
            query = query.Where(x => EF.Functions.ILike(x.Street, pattern));
        }

        if (!string.IsNullOrWhiteSpace(city))
        {
            var pattern = $"%{city.Trim()}%";
            query = query.Where(x => EF.Functions.ILike(x.City.Name, pattern));
        }

        if (!string.IsNullOrWhiteSpace(country))
        {
            var pattern = $"%{country.Trim()}%";
            query = query.Where(x => EF.Functions.ILike(x.City.Country.Name, pattern));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var selectedColumns = NormalizeColumns(columns);

        query = ApplySorting(query, sortBy, sortDirection);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new AddressEntryResponse
            {
                Id = x.Id,
                FirstName = selectedColumns.Contains("firstname") ? x.Person.FirstName : null,
                LastName = selectedColumns.Contains("lastname") ? x.Person.LastName : null,
                Street = selectedColumns.Contains("street") ? x.Street : null,
                HouseNumber = selectedColumns.Contains("housenumber") ? x.HouseNumber : null,
                CityId = x.CityId,
                CityName = selectedColumns.Contains("city") ? x.City.Name : null,
                PostalCode = selectedColumns.Contains("postalcode") ? x.City.PostalCode : null,
                CountryId = selectedColumns.Contains("country") ? x.City.CountryId : 0,
                CountryName = selectedColumns.Contains("country") ? x.City.Country.Name : null,
                CountryIsoCode = selectedColumns.Contains("country") ? x.City.Country.IsoCode : null
            })
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    private static IQueryable<AddressEntry> ApplySorting(
        IQueryable<AddressEntry> query,
        string? sortBy,
        string? sortDirection)
    {
        var isDescending = string.Equals(sortDirection, "desc", StringComparison.OrdinalIgnoreCase);
        var normalizedSortBy = sortBy?.Trim().ToLowerInvariant();

        return normalizedSortBy switch
        {
            "firstname" => isDescending
                ? query.OrderByDescending(x => x.Person.FirstName).ThenByDescending(x => x.Person.LastName)
                : query.OrderBy(x => x.Person.FirstName).ThenBy(x => x.Person.LastName),
            "street" => isDescending
                ? query.OrderByDescending(x => x.Street).ThenByDescending(x => x.HouseNumber)
                : query.OrderBy(x => x.Street).ThenBy(x => x.HouseNumber),
            "city" => isDescending
                ? query.OrderByDescending(x => x.City.Name).ThenByDescending(x => x.Person.LastName)
                : query.OrderBy(x => x.City.Name).ThenBy(x => x.Person.LastName),
            "postalcode" => isDescending
                ? query.OrderByDescending(x => x.City.PostalCode).ThenByDescending(x => x.Person.LastName)
                : query.OrderBy(x => x.City.PostalCode).ThenBy(x => x.Person.LastName),
            "country" => isDescending
                ? query.OrderByDescending(x => x.City.Country.Name).ThenByDescending(x => x.Person.LastName)
                : query.OrderBy(x => x.City.Country.Name).ThenBy(x => x.Person.LastName),
            _ => isDescending
                ? query.OrderByDescending(x => x.Person.LastName).ThenByDescending(x => x.Person.FirstName)
                : query.OrderBy(x => x.Person.LastName).ThenBy(x => x.Person.FirstName)
        };
    }

    private static HashSet<string> NormalizeColumns(string[]? columns)
    {
        var normalized = (columns ?? [])
            .Select(column => column.Trim().ToLowerInvariant())
            .Where(column => !string.IsNullOrWhiteSpace(column))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        if (normalized.Count == 0)
        {
            normalized.UnionWith(AddressEntryQueryOptions.DefaultColumns);
        }

        return normalized;
    }
}
