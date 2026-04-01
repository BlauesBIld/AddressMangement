using TechChallengeBackEnd.Contracts.Requests;
using TechChallengeBackEnd.Contracts.Responses;

namespace TechChallengeBackEnd.Interfaces.Services;

public interface ICountryService
{
    Task<IReadOnlyList<CountryResponse>> GetAsync(CancellationToken cancellationToken = default);
    Task<CountryResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<CountryResponse> CreateAsync(CreateCountryRequest request, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int id, UpdateCountryRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
