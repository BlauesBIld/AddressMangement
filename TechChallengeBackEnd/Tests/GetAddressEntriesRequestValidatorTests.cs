using TechChallengeBackEnd.Contracts.Requests;
using TechChallengeBackEnd.Validators;

namespace Tests;

public class GetAddressEntriesRequestValidatorTests
{
    private readonly GetAddressEntriesRequestValidator _validator = new();

    [Fact]
    public void Validate_ShouldReturnError_WhenSortByIsUnsupported()
    {
        var request = new GetAddressEntriesRequest
        {
            SortBy = "unsupported",
            Page = 1,
            PageSize = 10
        };

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(GetAddressEntriesRequest.SortBy));
    }

    [Fact]
    public void Validate_ShouldReturnError_WhenSortDirectionIsUnsupported()
    {
        var request = new GetAddressEntriesRequest
        {
            SortDirection = "sideways",
            Page = 1,
            PageSize = 10
        };

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(GetAddressEntriesRequest.SortDirection));
    }

    [Fact]
    public void Validate_ShouldReturnError_WhenColumnsContainUnsupportedValue()
    {
        var request = new GetAddressEntriesRequest
        {
            Columns = ["firstname", "invalid-column"],
            Page = 1,
            PageSize = 10
        };

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Columns[1]");
    }

    [Fact]
    public void Validate_ShouldNotReturnError_WhenQueryOptionsAreSupported()
    {
        var request = new GetAddressEntriesRequest
        {
            SortBy = "country",
            SortDirection = "desc",
            Columns = ["firstname", "lastname", "city"],
            Page = 1,
            PageSize = 10
        };

        var result = _validator.Validate(request);

        Assert.True(result.IsValid);
    }
}
