using System.ComponentModel.DataAnnotations;
namespace UTB.Casino.Application.Validation;
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public sealed class ValidBetAttribute : ValidationAttribute
{
 public override bool IsValid(object? value) => value is decimal amount && amount >= 1m && amount <= 100000m;
 public override string FormatErrorMessage(string name) => "Sázka musí být v rozmezí 1 až 100 000 Kč.";
}
