using UTB.Casino.Domain.Entities;
namespace UTB.Casino.Domain.Entities.Interfaces.Repository;
public interface IGameSessionRepository : IRepository<GameSession, int>
{
 IList<GameSession> GetHistory(int accountId);
 IList<GameSession> GetLatestByGame(int accountId);
 GameSession? CreateWithBet(int accountId, int gameId, decimal bet, string result);
 bool Settle(int sessionId, decimal payout, string result);
}
