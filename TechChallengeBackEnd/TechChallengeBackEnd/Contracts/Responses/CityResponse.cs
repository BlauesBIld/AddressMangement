namespace TechChallengeBackEnd.Contracts.Responses;

public sealed class CityResponse
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string PostalCode { get; init; } = string.Empty;
    public int CountryId { get; init; }
    public string CountryName { get; init; } = string.Empty;
    public string CountryIsoCode { get; init; } = string.Empty;
}
