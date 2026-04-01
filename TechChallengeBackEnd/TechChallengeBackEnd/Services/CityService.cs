using TechChallengeBackEnd.Contracts.Requests;
using TechChallengeBackEnd.Contracts.Responses;
using TechChallengeBackEnd.Domain;
using TechChallengeBackEnd.Interfaces.Repositories;
using TechChallengeBackEnd.Interfaces.Services;

namespace TechChallengeBackEnd.Services;

public sealed class CityService : ICityService
{
    private readonly ICityRepository _cityRepository;

    public CityService(ICityRepository cityRepository)
    {
        _cityRepository = cityRepository;
    }

    public async Task<IReadOnlyList<CityResponse>> GetAsync(
        GetCitiesRequest request,
        CancellationToken cancellationToken = default)
    {
        var cities = await _cityRepository.GetAsync(request.Search, cancellationToken);
        return cities.Select(MapToResponse).ToList();
    }

    public async Task<CityResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var city = await _cityRepository.GetByIdAsync(id, cancellationToken);
        return city is null ? null : MapToResponse(city);
    }

    public async Task<CityResponse> CreateAsync(CreateCityRequest request, CancellationToken cancellationToken = default)
    {
        var city = new City
        {
            Name = request.Name,
            PostalCode = request.PostalCode,
            CountryId = request.CountryId
        };

        var created = await _cityRepository.CreateAsync(city, cancellationToken);
        var loaded = await _cityRepository.GetByIdAsync(created.Id, cancellationToken);
        return MapToResponse(loaded!);
    }

    public async Task<bool> UpdateAsync(int id, UpdateCityRequest request, CancellationToken cancellationToken = default)
    {
        var city = await _cityRepository.GetByIdAsync(id, cancellationToken);
        if (city is null)
        {
            return false;
        }

        city.Name = request.Name;
        city.PostalCode = request.PostalCode;
        city.CountryId = request.CountryId;
        await _cityRepository.UpdateAsync(city, cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _cityRepository.DeleteAsync(id, cancellationToken);
    }

    private static CityResponse MapToResponse(City city)
    {
        return new CityResponse
        {
            Id = city.Id,
            Name = city.Name,
            PostalCode = city.PostalCode,
            CountryId = city.CountryId,
            CountryName = city.Country?.Name ?? string.Empty,
            CountryIsoCode = city.Country?.IsoCode ?? string.Empty
        };
    }
}
