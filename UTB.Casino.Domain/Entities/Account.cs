using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UTB.Casino.Domain.Entities.Interfaces;

namespace UTB.Casino.Domain.Entities;

public class Account : Entity<int>
{
    [Required, Range(0, 100000000)]
    public decimal Balance { get; set; }

    [Required, StringLength(3)]
    public string Currency { get; set; } = "CZK";

    [Required]
    public int UserId { get; set; }

    [NotMapped]
    public IUser<int>? User { get; set; }

    public ICollection<GameSession> GameSessions { get; set; } = new List<GameSession>();

    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();

    public ICollection<Bonus> Bonuses { get; set; } = new List<Bonus>();
}