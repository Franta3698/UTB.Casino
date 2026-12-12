using System.ComponentModel.DataAnnotations;
namespace UTB.Casino.Domain.Entities;
public class Transaction : Entity<int>
{
    [Required] public decimal Amount { get; set; }
    [Required] public DateTime Date { get; set; } = DateTime.UtcNow;
    [Required, StringLength(50)] public string Type { get; set; } = string.Empty;
    [StringLength(300)] public string? Description { get; set; }
    [Required] public int AccountId { get; set; }
    public Account Account { get; set; } = null!;
}
