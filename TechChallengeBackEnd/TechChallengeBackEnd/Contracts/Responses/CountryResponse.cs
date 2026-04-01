namespace TechChallengeBackEnd.Contracts.Responses;

public sealed class CountryResponse
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string IsoCode { get; init; } = string.Empty;
}
