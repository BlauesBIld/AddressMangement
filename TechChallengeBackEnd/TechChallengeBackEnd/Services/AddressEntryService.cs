using TechChallengeBackEnd.Common.Pagination;
using TechChallengeBackEnd.Contracts.Requests;
using TechChallengeBackEnd.Contracts.Responses;
using TechChallengeBackEnd.Domain;
using TechChallengeBackEnd.Interfaces.Repositories;
using TechChallengeBackEnd.Interfaces.Services;

namespace TechChallengeBackEnd.Services;

public sealed class AddressEntryService : IAddressEntryService
{
    private readonly IAddressEntryRepository _addressEntryRepository;

    public AddressEntryService(IAddressEntryRepository addressEntryRepository)
    {
        _addressEntryRepository = addressEntryRepository;
    }

    public async Task<AddressEntryResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var addressEntry = await _addressEntryRepository.GetByIdAsync(id, cancellationToken);
        return addressEntry is null ? null : MapToResponse(addressEntry);
    }

    public async Task<AddressEntryResponse> CreateAsync(CreateAddressEntryRequest request, CancellationToken cancellationToken = default)
    {
        var addressEntry = new AddressEntry
        {
            Person = new Person
            {
                FirstName = request.FirstName,
                LastName = request.LastName
            },
            Street = request.Street,
            HouseNumber = request.HouseNumber,
            CityId = request.CityId
        };

        var createdAddressEntry = await _addressEntryRepository.CreateAsync(addressEntry, cancellationToken);
        var loadedAddressEntry = await _addressEntryRepository.GetByIdAsync(createdAddressEntry.Id, cancellationToken);

        return MapToResponse(loadedAddressEntry!);
    }

    public async Task<bool> UpdateAsync(int id, UpdateAddressEntryRequest request, CancellationToken cancellationToken = default)
    {
        var existingAddressEntry = await _addressEntryRepository.GetByIdAsync(id, cancellationToken);
        if (existingAddressEntry is null)
        {
            return false;
        }

        existingAddressEntry.Person.FirstName = request.FirstName;
        existingAddressEntry.Person.LastName = request.LastName;
        existingAddressEntry.Street = request.Street;
        existingAddressEntry.HouseNumber = request.HouseNumber;
        existingAddressEntry.CityId = request.CityId;

        await _addressEntryRepository.UpdateAsync(existingAddressEntry, cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _addressEntryRepository.DeleteAsync(id, cancellationToken);
    }

    private static AddressEntryResponse MapToResponse(AddressEntry addressEntry)
    {
        return new AddressEntryResponse
        {
            Id = addressEntry.Id,
            FirstName = addressEntry.Person.FirstName,
            LastName = addressEntry.Person.LastName,
            Street = addressEntry.Street,
            HouseNumber = addressEntry.HouseNumber,
            CityId = addressEntry.CityId,
            CityName = addressEntry.City?.Name,
            PostalCode = addressEntry.City?.PostalCode,
            CountryId = addressEntry.City?.CountryId ?? 0,
            CountryName = addressEntry.City?.Country?.Name,
            CountryIsoCode = addressEntry.City?.Country?.IsoCode
        };
    }

    public async Task<PagedResult<AddressEntryResponse>> GetPagedAsync(
        GetAddressEntriesRequest request,
        CancellationToken cancellationToken = default)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize < 1 ? 10 : request.PageSize;
        pageSize = pageSize > 100 ? 100 : pageSize;

        var result = await _addressEntryRepository.GetPagedAsync(
            request.FirstName,
            request.LastName,
            request.Street,
            request.City,
            request.Country,
            request.SortBy,
            request.SortDirection,
            request.Columns,
            page,
            pageSize,
            cancellationToken);

        return new PagedResult<AddressEntryResponse>
        {
            Items = result.Items.ToList(),
            TotalCount = result.TotalCount,
            Page = page,
            PageSize = pageSize
        };
    }
}
