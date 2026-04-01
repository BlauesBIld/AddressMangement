using TechChallengeBackEnd.Contracts.Requests;
using TechChallengeBackEnd.Validators;

namespace Tests;

public class CreateAddressEntryRequestValidatorTests
{
    private readonly CreateAddressEntryRequestValidator _validator;

    public CreateAddressEntryRequestValidatorTests()
    {
        _validator = new CreateAddressEntryRequestValidator();
    }

    [Fact]
    public void Validate_ShouldReturnError_WhenFirstNameIsEmpty()
    {
        // Arrange
        var request = new CreateAddressEntryRequest
        {
            FirstName = "",
            LastName = "Doe",
            Street = "Main Street",
            HouseNumber = "123",
            CityId = 1
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateAddressEntryRequest.FirstName));
    }

    [Fact]
    public void Validate_ShouldReturnError_WhenCityIdIsZero()
    {
        // Arrange
        var request = new CreateAddressEntryRequest
        {
            FirstName = "John",
            LastName = "Doe",
            Street = "Main Street",
            HouseNumber = "123",
            CityId = 0
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateAddressEntryRequest.CityId));
    }

    [Fact]
    public void Validate_ShouldReturnError_WhenHouseNumberDoesNotContainDigits()
    {
        var request = new CreateAddressEntryRequest
        {
            FirstName = "John",
            LastName = "Doe",
            Street = "Main Street",
            HouseNumber = "test",
            CityId = 1
        };

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateAddressEntryRequest.HouseNumber));
    }

    [Fact]
    public void Validate_ShouldNotReturnError_WhenRequestIsValid()
    {
        // Arrange
        var request = new CreateAddressEntryRequest
        {
            FirstName = "John",
            LastName = "Doe",
            Street = "Main Street",
            HouseNumber = "123",
            CityId = 1
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        Assert.True(result.IsValid);
    }
}
