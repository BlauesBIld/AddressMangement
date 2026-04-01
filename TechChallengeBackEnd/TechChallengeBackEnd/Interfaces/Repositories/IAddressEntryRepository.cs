using TechChallengeBackEnd.Contracts.Responses;
using TechChallengeBackEnd.Domain;

namespace TechChallengeBackEnd.Interfaces.Repositories;

public interface IAddressEntryRepository
{
    Task<AddressEntry?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<AddressEntry> CreateAsync(AddressEntry addressEntry, CancellationToken cancellationToken = default);
    Task UpdateAsync(AddressEntry addressEntry, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<AddressEntryResponse> Items, int TotalCount)> GetPagedAsync(
        string? firstName,
        string? lastName,
        string? street,
        string? city,
        string? country,
        string? sortBy,
        string? sortDirection,
        string[]? columns,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
}
