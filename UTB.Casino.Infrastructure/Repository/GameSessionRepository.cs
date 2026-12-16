using System.Data;
using Microsoft.EntityFrameworkCore;
using UTB.Casino.Domain.Entities;
using UTB.Casino.Domain.Entities.Interfaces.Repository;
using UTB.Casino.Infrastructure.Database;

namespace UTB.Casino.Infrastructure.Repository;

public class GameSessionRepository : Repository<GameSession, int>, IGameSessionRepository
{
    private readonly CasinoDbContext _context;

    public GameSessionRepository(CasinoDbContext context)
        : base(context)
    {
        _context = context;
    }

    public IList<GameSession> GetHistory(int accountId)
    {
        return _context.GameSessions
            .Include(session => session.Game)
            .Where(session => session.AccountId == accountId)
            .OrderByDescending(session => session.StartTime)
            .Take(100)
            .ToList();
    }

<<<<<<< HEAD
    public IList<GameSession> GetLatestByGame(int accountId)
    {
        var gameIds = _context.GameSessions
            .Where(session => session.AccountId == accountId)
            .Select(session => session.GameId)
            .Distinct()
            .ToList();

        var latestSessions = new List<GameSession>();

        foreach (var gameId in gameIds)
        {
            var latestSession = _context.GameSessions
                .Include(session => session.Game)
                .Where(session => session.AccountId == accountId && session.GameId == gameId)
                .OrderByDescending(session => session.StartTime)
                .FirstOrDefault();

            if (latestSession != null)
            {
                latestSessions.Add(latestSession);
            }
        }

        return latestSessions;
    }

=======
>>>>>>> 0ceb6d8aef38cbfa368dc46f2dcd2d47c9b217aa
    public GameSession? CreateWithBet(
        int accountId,
        int gameId,
        decimal bet,
        string result)
    {
        using var transaction = _context.Database.BeginTransaction(
            IsolationLevel.Serializable);

        var account = _context.Accounts
            .FirstOrDefault(item => item.Id == accountId);

        var game = _context.Games
            .FirstOrDefault(item => item.Id == gameId && item.IsActive);

        if (account == null || game == null ||
            bet < game.Cost || bet <= 0 || account.Balance < bet)
        {
            return null;
        }

        account.Balance -= bet;

        _context.Transactions.Add(new Transaction
        {
            AccountId = accountId,
            Amount = -bet,
            Type = "Bet",
            Description = $"Sázka ve hře {game.Name}",
            Date = DateTime.UtcNow
        });

        var session = new GameSession
        {
            AccountId = accountId,
            GameId = gameId,
            StartTime = DateTime.UtcNow,
            BetAmount = bet,
            Exchange = 0m,
            Result = result
        };

        _context.GameSessions.Add(session);
        _context.SaveChanges();
        transaction.Commit();

        return session;
    }

    public bool Settle(int sessionId, decimal payout, string result)
    {
        using var transaction = _context.Database.BeginTransaction(
            IsolationLevel.Serializable);

        var session = _context.GameSessions
            .FirstOrDefault(item => item.Id == sessionId);

        if (session == null || session.EndTime != null || payout < 0)
        {
            return false;
        }

        var account = _context.Accounts
            .FirstOrDefault(item => item.Id == session.AccountId);

        if (account == null)
        {
            return false;
        }

        account.Balance += payout;

        if (payout > 0)
        {
            _context.Transactions.Add(new Transaction
            {
                AccountId = account.Id,
                Amount = payout,
                Type = "Win",
                Description = $"Výhra ve hře #{session.GameId}",
                Date = DateTime.UtcNow
            });
        }

        session.Exchange = payout;
        session.Result = result;
        session.EndTime = DateTime.UtcNow;

        _context.SaveChanges();
        transaction.Commit();

        return true;
    }
}
