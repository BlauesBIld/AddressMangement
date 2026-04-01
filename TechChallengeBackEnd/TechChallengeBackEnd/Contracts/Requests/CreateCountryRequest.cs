namespace TechChallengeBackEnd.Contracts.Requests;

public sealed class CreateCountryRequest
{
    public string Name { get; init; } = string.Empty;
    public string IsoCode { get; init; } = string.Empty;
}
