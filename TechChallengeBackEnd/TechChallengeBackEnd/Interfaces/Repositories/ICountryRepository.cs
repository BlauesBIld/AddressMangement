using TechChallengeBackEnd.Domain;

namespace TechChallengeBackEnd.Interfaces.Repositories;

public interface ICountryRepository
{
    Task<IReadOnlyList<Country>> GetAsync(CancellationToken cancellationToken = default);
    Task<Country?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Country> CreateAsync(Country country, CancellationToken cancellationToken = default);
    Task UpdateAsync(Country country, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
