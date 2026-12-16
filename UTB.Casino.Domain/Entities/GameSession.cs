using System.ComponentModel.DataAnnotations;
namespace UTB.Casino.Domain.Entities;
public class GameSession : Entity<int>
{
    [Required] public DateTime StartTime { get; set; } = DateTime.UtcNow;
    public DateTime? EndTime { get; set; }
    [Required] public int GameId { get; set; }
    public Game Game { get; set; } = null!;
    [Required] public int AccountId { get; set; }
    public Account Account { get; set; } = null!;
    [Required] public decimal BetAmount { get; set; }
    [Required] public decimal Exchange { get; set; }
    [StringLength(100)] public string? Result { get; set; }
}
