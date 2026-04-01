namespace TechChallengeBackEnd.Contracts.Requests;

public sealed class CreateAddressEntryRequest
{
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string Street { get; init; } = string.Empty;
    public string HouseNumber { get; init; } = string.Empty;
    public int CityId { get; init; }
}