namespace TechChallengeBackEnd.Contracts.Requests;

public sealed class UpdateCountryRequest
{
    public string Name { get; init; } = string.Empty;
    public string IsoCode { get; init; } = string.Empty;
}
