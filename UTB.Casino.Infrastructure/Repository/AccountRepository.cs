using System.Data;
using Microsoft.EntityFrameworkCore;
using UTB.Casino.Domain.Entities;
using UTB.Casino.Domain.Entities.Interfaces.Repository;
using UTB.Casino.Infrastructure.Database;

namespace UTB.Casino.Infrastructure.Repository;

public class AccountRepository : Repository<Account, int>, IAccountRepository
{
    private readonly CasinoDbContext _context;

    public AccountRepository(CasinoDbContext context)
        : base(context)
    {
        _context = context;
    }

    public Account? GetByUserId(int userId)
    {
        return _context.Accounts
            .AsNoTracking()
            .FirstOrDefault(account => account.UserId == userId);
    }

    public bool ChangeBalance(
        int accountId,
        decimal delta,
        string transactionType,
        string? description = null)
    {
        using var transaction = _context.Database.BeginTransaction(
            IsolationLevel.Serializable);

        var account = _context.Accounts
            .FirstOrDefault(item => item.Id == accountId);

        if (account == null || account.Balance + delta < 0)
        {
            return false;
        }

        account.Balance += delta;

        _context.Transactions.Add(new Transaction
        {
            AccountId = accountId,
            Amount = delta,
            Type = transactionType,
            Description = description,
            Date = DateTime.UtcNow
        });

        _context.SaveChanges();
        transaction.Commit();

        return true;
    }
}
