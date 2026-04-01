using FluentValidation;
using TechChallengeBackEnd.Contracts.Requests;

namespace TechChallengeBackEnd.Validators;

public sealed class UpdateAddressEntryRequestValidator : AbstractValidator<UpdateAddressEntryRequest>
{
    private const string HouseNumberPattern = @"^(?=.*\d)[A-Za-z0-9\s/-]+$";

    public UpdateAddressEntryRequestValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.LastName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Street)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.HouseNumber)
            .NotEmpty()
            .MaximumLength(20)
            .Matches(HouseNumberPattern)
            .WithMessage("House number must contain at least one digit and may only include letters, numbers, spaces, '/' or '-'.");

        RuleFor(x => x.CityId)
            .GreaterThan(0);
    }
}
