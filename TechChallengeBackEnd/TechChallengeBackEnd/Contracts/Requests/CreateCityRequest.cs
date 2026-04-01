namespace TechChallengeBackEnd.Contracts.Requests;

public sealed class CreateCityRequest
{
    public string Name { get; init; } = string.Empty;
    public string PostalCode { get; init; } = string.Empty;
    public int CountryId { get; init; }
}
