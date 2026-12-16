using UTB.Casino.Domain.Entities;
namespace UTB.Casino.Application.Abstraction;
public interface IGameSessionAppService
{
    GameSession? Play(int accountId, int gameId, decimal bet, string gameType, string choice);
    IList<GameSession> GetHistory(int accountId);
    IList<GameSession> GetLatestByGame(int accountId);
    GameSession? GetById(int id);
    bool Settle(int sessionId, decimal payout, string result);
}
