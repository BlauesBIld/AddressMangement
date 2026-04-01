using TechChallengeBackEnd.Contracts.Requests;
using TechChallengeBackEnd.Contracts.Responses;
using TechChallengeBackEnd.Domain;
using TechChallengeBackEnd.Interfaces.Repositories;
using TechChallengeBackEnd.Interfaces.Services;

namespace TechChallengeBackEnd.Services;

public sealed class CountryService : ICountryService
{
    private readonly ICountryRepository _countryRepository;

    public CountryService(ICountryRepository countryRepository)
    {
        _countryRepository = countryRepository;
    }

    public async Task<IReadOnlyList<CountryResponse>> GetAsync(CancellationToken cancellationToken = default)
    {
        var countries = await _countryRepository.GetAsync(cancellationToken);
        return countries.Select(MapToResponse).ToList();
    }

    public async Task<CountryResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var country = await _countryRepository.GetByIdAsync(id, cancellationToken);
        return country is null ? null : MapToResponse(country);
    }

    public async Task<CountryResponse> CreateAsync(CreateCountryRequest request, CancellationToken cancellationToken = default)
    {
        var country = new Country
        {
            Name = request.Name,
            IsoCode = request.IsoCode.ToUpperInvariant()
        };

        var created = await _countryRepository.CreateAsync(country, cancellationToken);
        return MapToResponse(created);
    }

    public async Task<bool> UpdateAsync(int id, UpdateCountryRequest request, CancellationToken cancellationToken = default)
    {
        var country = await _countryRepository.GetByIdAsync(id, cancellationToken);
        if (country is null)
        {
            return false;
        }

        country.Name = request.Name;
        country.IsoCode = request.IsoCode.ToUpperInvariant();
        await _countryRepository.UpdateAsync(country, cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _countryRepository.DeleteAsync(id, cancellationToken);
    }

    private static CountryResponse MapToResponse(Country country)
    {
        return new CountryResponse
        {
            Id = country.Id,
            Name = country.Name,
            IsoCode = country.IsoCode
        };
    }
}
