using System.ComponentModel.DataAnnotations;
using UTB.Casino.Application.Validation;
<<<<<<< HEAD
using UTB.Casino.Domain.Entities;
=======
>>>>>>> 0ceb6d8aef38cbfa368dc46f2dcd2d47c9b217aa

namespace UTB.Casino.Application.ViewModels;

public class PlayViewModel
{
    [Required]
    public int GameId { get; set; }

    [Required]
    [ValidBet]
    public decimal Bet { get; set; } = 10m;

    [Required]
    [StringLength(30)]
    public string Choice { get; set; } = "red";

    [Range(0, 36, ErrorMessage = "Číslo rulety musí být v rozsahu 0 až 36.")]
    public int? RouletteNumber { get; set; }
<<<<<<< HEAD

    public GameSession? LastSession { get; set; }
=======
>>>>>>> 0ceb6d8aef38cbfa368dc46f2dcd2d47c9b217aa
}
