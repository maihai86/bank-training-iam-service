using System.Text.RegularExpressions;
using IamService.Domain.Common;

namespace IamService.Domain.ValueObjects;

public sealed record PhoneNumber
{
    private static readonly Regex PhoneRegex = new(
        @"^\+[1-9]\d{6,14}$",
        RegexOptions.Compiled);

    public string Value { get; }

    private PhoneNumber(string value)
    {
        Value = value;
    }

    public static Result<PhoneNumber> Create(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return Result<PhoneNumber>.Failure("Phone number cannot be empty.");

        var normalized = value.Trim();

        if (!PhoneRegex.IsMatch(normalized))
            return Result<PhoneNumber>.Failure("Phone number must be in international format (e.g. +84901234567).");

        return Result<PhoneNumber>.Success(new PhoneNumber(normalized));
    }

    public override string ToString() => Value;
}
