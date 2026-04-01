namespace TechChallengeBackEnd.Domain;

public class AddressEntry
{
    public int Id { get; set; }
    public string Street { get; set; } = string.Empty;
    public string HouseNumber { get; set; } = string.Empty;

    public int PersonId { get; set; }
    public Person Person { get; set; } = null!;

    public int CityId { get; set; }
    public City City { get; set; } = null!;
}
