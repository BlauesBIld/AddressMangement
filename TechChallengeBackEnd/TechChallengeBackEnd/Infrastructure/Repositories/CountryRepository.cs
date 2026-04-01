using Microsoft.EntityFrameworkCore;
using TechChallengeBackEnd.Domain;
using TechChallengeBackEnd.Infrastructure.Data;
using TechChallengeBackEnd.Interfaces.Repositories;

namespace TechChallengeBackEnd.Infrastructure.Repositories;

public sealed class CountryRepository : ICountryRepository
{
    private readonly AppDbContext _dbContext;

    public CountryRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Country>> GetAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Countries
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Country?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Countries.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<Country> CreateAsync(Country country, CancellationToken cancellationToken = default)
    {
        _dbContext.Countries.Add(country);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return country;
    }

    public async Task UpdateAsync(Country country, CancellationToken cancellationToken = default)
    {
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var country = await _dbContext.Countries.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (country is null)
        {
            return false;
        }

        _dbContext.Countries.Remove(country);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
