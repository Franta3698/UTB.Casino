using Microsoft.EntityFrameworkCore;
using UTB.Casino.Domain.Entities;
using UTB.Casino.Domain.Entities.Interfaces.Repository;
using UTB.Casino.Infrastructure.Database;

namespace UTB.Casino.Infrastructure.Repository;

public class BonusRepository : Repository<Bonus, int>, IBonusRepository
{
    private readonly CasinoDbContext _context;

    public BonusRepository(CasinoDbContext context) : base(context)
    {
        _context = context;
    }

    public IEnumerable<Bonus> GetAvailableForUser(int userId)
    {
        var now = DateTime.UtcNow;

        return _context.Bonuses
            .AsNoTracking()
            .Where(b => b.Account != null
                && b.Account.UserId == userId
                && !b.IsUsed
                && b.ValidUntil >= now)
            .OrderBy(b => b.ValidUntil)
            .ToList();
    }

    public bool Redeem(int bonusId, int userId)
    {
        using var dbTransaction = _context.Database.BeginTransaction();

        try
        {
            var bonus = _context.Bonuses
                .AsNoTracking()
                .Include(b => b.Account)
                .FirstOrDefault(b => b.Id == bonusId
                    && b.Account != null
                    && b.Account.UserId == userId);

            if (bonus == null || bonus.IsUsed || bonus.ValidUntil < DateTime.UtcNow)
            {
                dbTransaction.Rollback();
                return false;
            }

            // Podmíněná aktualizace zabrání dvojímu vyzvednutí stejného bonusu.
            var claimed = _context.Bonuses
                .Where(b => b.Id == bonusId
                    && b.AccountId == bonus.AccountId
                    && !b.IsUsed
                    && b.ValidUntil >= DateTime.UtcNow)
                .ExecuteUpdate(setters => setters.SetProperty(b => b.IsUsed, true));

            if (claimed != 1)
            {
                dbTransaction.Rollback();
                return false;
            }

            var credited = _context.Accounts
                .Where(a => a.Id == bonus.AccountId && a.UserId == userId)
                .ExecuteUpdate(setters => setters.SetProperty(
                    a => a.Balance, a => a.Balance + bonus.Amount));

            if (credited != 1)
            {
                dbTransaction.Rollback();
                return false;
            }

            _context.Transactions.Add(new Transaction
            {
                AccountId = bonus.AccountId,
                Amount = bonus.Amount,
                Date = DateTime.UtcNow,
                Type = "Bonus",
                Description = $"Vyzvednutí bonusu: {bonus.Title}"
            });

            _context.SaveChanges();
            dbTransaction.Commit();
            return true;
        }
        catch
        {
            dbTransaction.Rollback();
            throw;
        }
    }
}
