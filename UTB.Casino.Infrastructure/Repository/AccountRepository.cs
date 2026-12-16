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
        var account = _context.Accounts.FirstOrDefault(a => a.Id == accountId);

        if (account == null)
        {
            return false;
        }

        if (delta == 0m || account.Balance + delta < 0m)
        {
            return false;
        }

        account.Balance += delta;
        return _context.SaveChanges() > 0;
    }
}