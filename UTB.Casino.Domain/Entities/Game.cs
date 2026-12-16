using System.ComponentModel.DataAnnotations;
namespace UTB.Casino.Domain.Entities;
public class Game : Entity<int>
{
    [Required, StringLength(50)] public string Name { get; set; } = string.Empty;
    [StringLength(1000)] public string? Description { get; set; }
    [Required, Range(typeof(decimal), "0.01", "100000")] public decimal Cost { get; set; }
    [StringLength(500)] public string? Picture { get; set; }
    [StringLength(200)] public string? AltPicture { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<GameSession> GameSessions { get; set; } = new List<GameSession>();
}
