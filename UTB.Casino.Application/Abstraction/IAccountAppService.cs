using UTB.Casino.Domain.Entities;

namespace UTB.Casino.Application.Abstraction;

public interface IAccountAppService
{
    decimal GetBalance(int accountId);

    Account? GetByUserId(int userId);

    bool Deposit(int accountId, decimal amount);

    bool Withdraw(int accountId, decimal amount);

    IEnumerable<Bonus> GetAvailableBonuses(int userId);

    bool RedeemBonus(int bonusId, int userId);
}
