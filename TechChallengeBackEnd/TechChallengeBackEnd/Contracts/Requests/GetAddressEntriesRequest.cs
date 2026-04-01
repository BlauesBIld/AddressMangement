namespace TechChallengeBackEnd.Contracts.Requests;

public sealed class GetAddressEntriesRequest
{
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public string? Street { get; init; }
    public string? City { get; init; }
    public string? Country { get; init; }
    public string? SortBy { get; init; }
    public string? SortDirection { get; init; }
    public string[]? Columns { get; init; }

    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}
