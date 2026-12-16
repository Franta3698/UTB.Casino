using UTB.Casino.Domain.Entities;
namespace UTB.Casino.Domain.Entities.Interfaces.Repository;
public interface IGameSessionRepository : IRepository<GameSession, int>
{
 IList<GameSession> GetHistory(int accountId);
<<<<<<< HEAD
 IList<GameSession> GetLatestByGame(int accountId);
=======
>>>>>>> 0ceb6d8aef38cbfa368dc46f2dcd2d47c9b217aa
 GameSession? CreateWithBet(int accountId, int gameId, decimal bet, string result);
 bool Settle(int sessionId, decimal payout, string result);
}
