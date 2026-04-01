using TechChallengeBackEnd.Domain;

namespace TechChallengeBackEnd.Interfaces.Repositories;

public interface ICityRepository
{
    Task<IReadOnlyList<City>> GetAsync(string? search, CancellationToken cancellationToken = default);
    Task<City?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<City> CreateAsync(City city, CancellationToken cancellationToken = default);
    Task UpdateAsync(City city, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
