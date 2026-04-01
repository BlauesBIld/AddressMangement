namespace TechChallengeBackEnd.Contracts.Responses;

public sealed class AuthSessionResponse
{
    public string Username { get; init; } = string.Empty;
    public string Role { get; init; } = string.Empty;
    public string Token { get; init; } = string.Empty;
}
