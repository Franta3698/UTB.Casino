using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace UTB.Casino.Domain.Validation;

/// <summary>
/// Validates a decimal amount without parsing range constants using the current UI culture.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class DecimalRangeAttribute : ValidationAttribute
{
    private readonly decimal _minimum;
    private readonly decimal _maximum;

    public DecimalRangeAttribute(double minimum, double maximum)
    {
        _minimum = (decimal)minimum;
        _maximum = (decimal)maximum;
    }

    public override bool IsValid(object? value)
    {
        if (value is null)
            return true;

        try
        {
            var amount = Convert.ToDecimal(value, CultureInfo.InvariantCulture);
            return amount >= _minimum && amount <= _maximum;
        }
        catch (Exception ex) when (
            ex is FormatException or InvalidCastException or OverflowException)
        {
            return false;
        }
    }

    public override string FormatErrorMessage(string name) =>
        ErrorMessage ?? $"{name} musí být v rozsahu {_minimum} až {_maximum}.";
}