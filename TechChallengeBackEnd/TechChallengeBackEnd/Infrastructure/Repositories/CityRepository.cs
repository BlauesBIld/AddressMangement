using Microsoft.EntityFrameworkCore;
using TechChallengeBackEnd.Domain;
using TechChallengeBackEnd.Infrastructure.Data;
using TechChallengeBackEnd.Interfaces.Repositories;

namespace TechChallengeBackEnd.Infrastructure.Repositories;

public sealed class CityRepository : ICityRepository
{
    private readonly AppDbContext _dbContext;

    public CityRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<City>> GetAsync(string? search, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Cities
            .Include(x => x.Country)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            query = query.Where(x =>
                EF.Functions.ILike(x.Name, pattern) ||
                EF.Functions.ILike(x.PostalCode, pattern) ||
                (x.Country != null && EF.Functions.ILike(x.Country.Name, pattern)));
        }

        return await query
            .OrderBy(x => x.Name)
            .Take(20)
            .ToListAsync(cancellationToken);
    }

    public async Task<City?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Cities
            .Include(x => x.Country)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<City> CreateAsync(City city, CancellationToken cancellationToken = default)
    {
        _dbContext.Cities.Add(city);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return city;
    }

    public async Task UpdateAsync(City city, CancellationToken cancellationToken = default)
    {
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var city = await _dbContext.Cities.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (city is null)
        {
            return false;
        }

        _dbContext.Cities.Remove(city);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
