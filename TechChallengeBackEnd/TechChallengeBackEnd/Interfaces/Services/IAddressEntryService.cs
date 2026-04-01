using TechChallengeBackEnd.Common.Pagination;
using TechChallengeBackEnd.Contracts.Requests;
using TechChallengeBackEnd.Contracts.Responses;

namespace TechChallengeBackEnd.Interfaces.Services;

public interface IAddressEntryService
{
    Task<AddressEntryResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<AddressEntryResponse> CreateAsync(CreateAddressEntryRequest request, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int id, UpdateAddressEntryRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<PagedResult<AddressEntryResponse>> GetPagedAsync(
        GetAddressEntriesRequest request,
        CancellationToken cancellationToken = default);
}