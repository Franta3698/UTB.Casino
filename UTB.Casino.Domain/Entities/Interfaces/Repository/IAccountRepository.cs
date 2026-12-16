namespace UTB.Casino.Domain.Entities.Interfaces.Repository;

public interface IAccountRepository : IRepository<Account, int>
{
    Account? GetByUserId(int userId);

    bool ChangeBalance(
        int accountId,
        decimal delta,
        string transactionType,
        string? description = null);
}