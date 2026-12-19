using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Day08.ValidationErrorHandling.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class EthiopianMobileAttribute : ValidationAttribute
{
    public EthiopianMobileAttribute() => ErrorMessage = "Enter a valid Ethiopian mobile number, for example 0912345678 or +251912345678.";

    public override bool IsValid(object? value)
    {
        if (value is null) return true; // [Required] handles missing values.
        var text = value.ToString()!;
        return Regex.IsMatch(text, @"^(?:\+251|0)9\d{8}$");
    }
}
