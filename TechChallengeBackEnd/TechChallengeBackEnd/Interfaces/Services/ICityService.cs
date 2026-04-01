using TechChallengeBackEnd.Contracts.Requests;
using TechChallengeBackEnd.Contracts.Responses;

namespace TechChallengeBackEnd.Interfaces.Services;

public interface ICityService
{
    Task<IReadOnlyList<CityResponse>> GetAsync(GetCitiesRequest request, CancellationToken cancellationToken = default);
    Task<CityResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<CityResponse> CreateAsync(CreateCityRequest request, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int id, UpdateCityRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
