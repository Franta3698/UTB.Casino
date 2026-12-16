using Microsoft.EntityFrameworkCore;
using UTB.Casino.Application.Abstraction;
using UTB.Casino.Domain.Entities;
using UTB.Casino.Infrastructure.Database;

namespace UTB.Casino.Infrastructure.Repository;

public class AdminDataService : IAdminDataService
{
    private readonly CasinoDbContext _db;

    public AdminDataService(CasinoDbContext db) => _db = db;

    public IList<Account> Accounts() => _db.Accounts.Include(a => a.Transactions).OrderBy(a => a.Id).ToList();
    public Account? Account(int id) => _db.Accounts.Find(id);

    public bool Save(Account v)
    {
        var e = _db.Accounts.Find(v.Id);
        if (e == null || v.Balance < 0) return false;
        var delta = v.Balance - e.Balance;
        e.Balance = v.Balance;
        e.Currency = v.Currency;
        if (delta != 0)
            _db.Transactions.Add(new Transaction { AccountId = e.Id, Amount = delta, Type = "AdminAdjustment", Description = "Administrátorská úprava zůstatku", Date = DateTime.UtcNow });
        _db.SaveChanges();
        return true;
    }

    public IList<Bonus> Bonuses() => _db.Bonuses.Include(b => b.Account).OrderBy(b => b.Id).ToList();
    public Bonus? Bonus(int id) => _db.Bonuses.Find(id);

    public bool Save(Bonus v)
    {
        // Ověříme cizí klíč a přiřadíme existující, EF sledovanou entitu Account.
        var account = _db.Accounts.Find(v.AccountId);
        if (account == null) return false;

        if (v.Id == 0)
        {
            v.ValidUntil = DateTime.SpecifyKind(v.ValidUntil, DateTimeKind.Utc);
            v.Account = account;
            _db.Bonuses.Add(v);
        }
        else
        {
            var e = _db.Bonuses.Find(v.Id);
            if (e == null) return false;
            e.Title = v.Title;
            e.Amount = v.Amount;
            e.ValidUntil = DateTime.SpecifyKind(v.ValidUntil, DateTimeKind.Utc);
            e.IsUsed = v.IsUsed;
            e.Account = account;
            e.AccountId = account.Id;
        }
        _db.SaveChanges();
        return true;
    }

    public bool DeleteBonus(int id)
    {
        var e = _db.Bonuses.Find(id);
        if (e == null) return false;
        _db.Bonuses.Remove(e);
        _db.SaveChanges();
        return true;
    }

    public IList<Transaction> Transactions() => _db.Transactions.Include(t => t.Account).OrderByDescending(t => t.Date).ToList();
    public Transaction? Transaction(int id) => _db.Transactions.Find(id);

    public bool Save(Transaction v)
    {
        if (!_db.Accounts.Any(a => a.Id == v.AccountId)) return false;

        if (v.Id == 0)
        {
            v.Date = DateTime.SpecifyKind(v.Date, DateTimeKind.Utc);
            _db.Transactions.Add(v);
        }
        else
        {
            var e = _db.Transactions.Find(v.Id);
            if (e == null) return false;
            e.Amount = v.Amount;
            e.Date = DateTime.SpecifyKind(v.Date, DateTimeKind.Utc);
            e.Type = v.Type;
            e.Description = v.Description;
            e.AccountId = v.AccountId;
        }
        _db.SaveChanges();
        return true;
    }

    public bool DeleteTransaction(int id)
    {
        var e = _db.Transactions.Find(id);
        if (e == null) return false;
        _db.Transactions.Remove(e);
        _db.SaveChanges();
        return true;
    }

    public IList<GameSession> Sessions() => _db.GameSessions.Include(s => s.Game).Include(s => s.Account).OrderByDescending(s => s.StartTime).ToList();
    public GameSession? Session(int id) => _db.GameSessions.Find(id);

    public bool Save(GameSession v)
    {
        var e = _db.GameSessions.Find(v.Id);
        if (e == null || !_db.Games.Any(g => g.Id == v.GameId) ||
            !_db.Accounts.Any(a => a.Id == v.AccountId) ||
            v.BetAmount < 0 || v.Exchange < 0)
            return false;

        e.StartTime = DateTime.SpecifyKind(v.StartTime, DateTimeKind.Utc);
        e.EndTime = v.EndTime.HasValue ? DateTime.SpecifyKind(v.EndTime.Value, DateTimeKind.Utc) : null;
        e.GameId = v.GameId;
        e.AccountId = v.AccountId;
        e.BetAmount = v.BetAmount;
        e.Exchange = v.Exchange;
        e.Result = v.Result;
        _db.SaveChanges();
        return true;
    }

    public bool DeleteSession(int id)
    {
        var e = _db.GameSessions.Find(id);
        if (e == null) return false;
        _db.GameSessions.Remove(e);
        _db.SaveChanges();
        return true;
    }
}
