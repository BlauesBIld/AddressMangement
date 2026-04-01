using FluentValidation;
using TechChallengeBackEnd.Common;
using TechChallengeBackEnd.Contracts.Requests;

namespace TechChallengeBackEnd.Validators;

public sealed class GetAddressEntriesRequestValidator : AbstractValidator<GetAddressEntriesRequest>
{
    public GetAddressEntriesRequestValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100);

        RuleFor(x => x.SortBy)
            .Must(value => string.IsNullOrWhiteSpace(value) ||
                           AddressEntryQueryOptions.AllowedSortFields.Contains(
                               value.Trim(),
                               StringComparer.OrdinalIgnoreCase))
            .WithMessage($"SortBy must be one of: {string.Join(", ", AddressEntryQueryOptions.AllowedSortFields)}.");

        RuleFor(x => x.SortDirection)
            .Must(value => string.IsNullOrWhiteSpace(value) ||
                           AddressEntryQueryOptions.AllowedSortDirections.Contains(
                               value.Trim(),
                               StringComparer.OrdinalIgnoreCase))
            .WithMessage("SortDirection must be either 'asc' or 'desc'.");

        RuleForEach(x => x.Columns)
            .Must(value => !string.IsNullOrWhiteSpace(value) &&
                           AddressEntryQueryOptions.AllowedColumns.Contains(
                               value.Trim(),
                               StringComparer.OrdinalIgnoreCase))
            .WithMessage($"Columns must only contain: {string.Join(", ", AddressEntryQueryOptions.AllowedColumns)}.");
    }
}
