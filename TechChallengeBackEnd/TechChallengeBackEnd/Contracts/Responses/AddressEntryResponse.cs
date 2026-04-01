namespace TechChallengeBackEnd.Contracts.Responses;

public sealed class AddressEntryResponse
{
    public int Id { get; init; }
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public string? Street { get; init; }
    public string? HouseNumber { get; init; }

    public int CityId { get; init; }
    public string? CityName { get; init; }
    public string? PostalCode { get; init; }

    public int CountryId { get; init; }
    public string? CountryName { get; init; }
    public string? CountryIsoCode { get; init; }
}
