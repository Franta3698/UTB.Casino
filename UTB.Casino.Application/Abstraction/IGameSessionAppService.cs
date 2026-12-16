using UTB.Casino.Domain.Entities;
namespace UTB.Casino.Application.Abstraction;
public interface IGameSessionAppService
{
    GameSession? Play(int accountId, int gameId, decimal bet, string gameType, string choice);
    IList<GameSession> GetHistory(int accountId);
<<<<<<< HEAD
    IList<GameSession> GetLatestByGame(int accountId);
=======
>>>>>>> 0ceb6d8aef38cbfa368dc46f2dcd2d47c9b217aa
    GameSession? GetById(int id);
    bool Settle(int sessionId, decimal payout, string result);
}
