using UTB.Casino.Application.Abstraction;
using UTB.Casino.Domain.Entities;
using UTB.Casino.Domain.Entities.Interfaces.Repository;

namespace UTB.Casino.Application.Implementation;

public class GameSessionAppService : IGameSessionAppService
{
    private readonly IGameSessionRepository _sessions;
    private readonly IGameRepository _games;

    public GameSessionAppService(
        IGameSessionRepository sessions,
        IGameRepository games)
    {
        _sessions = sessions;
        _games = games;
    }

    public GameSession? Play(
        int accountId,
        int gameId,
        decimal bet,
        string gameType,
        string choice)
    {
        var game = _games.GetById(gameId);

        if (game == null || !game.IsActive ||
            bet <= 0 || bet > 100000 || bet < game.Cost)
        {
            return null;
        }

        return _sessions.CreateWithBet(
            accountId,
            gameId,
            bet,
            $"{gameType}:{choice}");
    }

    public IList<GameSession> GetHistory(int accountId)
    {
        return _sessions.GetHistory(accountId);
    }

<<<<<<< HEAD
    public IList<GameSession> GetLatestByGame(int accountId)
    {
        return _sessions.GetLatestByGame(accountId);
    }

=======
>>>>>>> 0ceb6d8aef38cbfa368dc46f2dcd2d47c9b217aa
    public GameSession? GetById(int id)
    {
        return _sessions.GetById(id);
    }

    public bool Settle(int sessionId, decimal payout, string result)
    {
        return _sessions.Settle(sessionId, payout, result);
    }
}
