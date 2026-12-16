using System.ComponentModel.DataAnnotations;
using UTB.Casino.Domain.Validation;

namespace UTB.Casino.Domain.Entities;

public class Bonus : Entity<int>
{
    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required, DecimalRange(0.01, 100000, ErrorMessage = "Hodnota bonusu musí být v rozsahu 0,01 až 100 000.")]
    public decimal Amount { get; set; }

    [Required]
    public DateTime ValidUntil { get; set; }

    [Required]
    public bool IsUsed { get; set; }

    [Required]
    public int AccountId { get; set; }

    // Navigační vlastnost je nullable: formulář posílá AccountId,
    // nikoliv celý objekt Account. Vztah v EF zůstává povinný díky AccountId.
    public Account? Account { get; set; }
}
