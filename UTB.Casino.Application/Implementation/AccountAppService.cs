using UTB.Casino.Application.Abstraction;
using UTB.Casino.Domain.Entities;
using UTB.Casino.Domain.Entities.Interfaces.Repository;

namespace UTB.Casino.Application.Implementation;

public class AccountAppService : IAccountAppService
{
    private readonly IAccountRepository _accounts;
    private readonly IBonusRepository _bonuses;

    public AccountAppService(
        IAccountRepository accounts,
        IBonusRepository bonuses)
    {
        _accounts = accounts;
        _bonuses = bonuses;
    }

    public decimal GetBalance(int accountId) =>
        _accounts.GetById(accountId)?.Balance ?? 0m;

    public Account? GetByUserId(int userId) =>
        _accounts.GetByUserId(userId);

    public bool Deposit(int accountId, decimal amount) =>
        amount > 0 && _accounts.ChangeBalance(
            accountId, amount, "Deposit", "Vklad virtuálních prostředků");

    public bool Withdraw(int accountId, decimal amount) =>
        amount > 0 && _accounts.ChangeBalance(
            accountId, -amount, "Withdraw", "Výběr virtuálních prostředků");

    public IEnumerable<Bonus> GetAvailableBonuses(int userId) =>
        _bonuses.GetAvailableForUser(userId);

    public bool RedeemBonus(int bonusId, int userId) =>
        _bonuses.Redeem(bonusId, userId);
}
