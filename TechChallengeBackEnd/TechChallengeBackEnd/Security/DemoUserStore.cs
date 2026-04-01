using TechChallengeBackEnd.Contracts.Responses;

namespace TechChallengeBackEnd.Security;

public static class DemoUserStore
{
    public const string AdminRole = "admin";
    public const string UserRole = "user";
    public const string GuestRole = "guest";

    private static readonly IReadOnlyList<DemoUser> Users =
    [
        new("admin", "admin123", AdminRole, "admin-token"),
        new("user", "user123", UserRole, "user-token"),
        new("guest", "guest123", GuestRole, "guest-token")
    ];

    public static DemoUser? FindByCredentials(string username, string password)
    {
        return Users.FirstOrDefault(user =>
            string.Equals(user.Username, username, StringComparison.OrdinalIgnoreCase) &&
            user.Password == password);
    }

    public static DemoUser? FindByToken(string token)
    {
        return Users.FirstOrDefault(user => user.Token == token);
    }

    public sealed record DemoUser(string Username, string Password, string Role, string Token)
    {
        public AuthSessionResponse ToSessionResponse() => new()
        {
            Username = Username,
            Role = Role,
            Token = Token
        };
    }
}
