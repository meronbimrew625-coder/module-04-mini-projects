using System.ComponentModel.DataAnnotations;

namespace Day08.ValidationErrorHandling.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class EtbAmountAttribute : ValidationAttribute
{
    public decimal Minimum { get; }
    public decimal Maximum { get; }

    public EtbAmountAttribute(double minimum = 0.01, double maximum = 1000000)
    {
        Minimum = (decimal)minimum;
        Maximum = (decimal)maximum;
        ErrorMessage = $"Amount must be between {Minimum:0.00} and {Maximum:0.00} ETB.";
    }

    public override bool IsValid(object? value)
    {
        if (value is null) return true;
        if (value is not decimal amount) return false;
        return amount >= Minimum && amount <= Maximum && decimal.Round(amount, 2) == amount;
    }
}
