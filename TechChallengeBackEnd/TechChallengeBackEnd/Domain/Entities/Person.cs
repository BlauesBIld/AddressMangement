namespace TechChallengeBackEnd.Domain;

public class Person
{
    public int Id { get; set; }

    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    public ICollection<AddressEntry> AddressEntries { get; set; } = new List<AddressEntry>();
}
