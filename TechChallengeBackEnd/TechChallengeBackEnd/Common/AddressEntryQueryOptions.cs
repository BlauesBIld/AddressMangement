namespace TechChallengeBackEnd.Common;

public static class AddressEntryQueryOptions
{
    public static readonly string[] AllowedSortFields =
    [
        "firstname",
        "lastname",
        "street",
        "city",
        "postalcode",
        "country"
    ];

    public static readonly string[] AllowedSortDirections =
    [
        "asc",
        "desc"
    ];

    public static readonly string[] AllowedColumns =
    [
        "firstname",
        "lastname",
        "street",
        "housenumber",
        "city",
        "postalcode",
        "country"
    ];

    public static readonly string[] DefaultColumns =
    [
        "firstname",
        "lastname",
        "street",
        "housenumber",
        "city",
        "postalcode"
    ];
}
