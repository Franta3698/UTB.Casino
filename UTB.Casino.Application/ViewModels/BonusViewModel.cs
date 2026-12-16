using System.ComponentModel.DataAnnotations;
using UTB.Casino.Domain.Validation;

namespace UTB.Casino.Application.ViewModels;

public class BonusViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [DecimalRange(0.01, 100000, ErrorMessage = "Hodnota bonusu musí být v rozsahu 0,01 až 100 000.")]
    public double Amount { get; set; }

    [Required]
    public DateTime ValidUntil { get; set; }

    [Required]
    public bool IsUsed { get; set; }

    [Required]
    public int AccountId { get; set; }
}