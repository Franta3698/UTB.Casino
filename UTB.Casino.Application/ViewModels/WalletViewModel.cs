using UTB.Casino.Domain.Entities;

namespace UTB.Casino.Application.ViewModels;

public class WalletViewModel
{
    public decimal Balance { get; set; }

    public IReadOnlyList<Bonus> AvailableBonuses { get; set; } = Array.Empty<Bonus>();
}
