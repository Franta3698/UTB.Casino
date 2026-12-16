using UTB.Casino.Application.Abstraction;
using UTB.Casino.Domain.Entities;
using UTB.Casino.Domain.Entities.Interfaces.Repository;
namespace UTB.Casino.Application.Implementation;
public class GameAppService : IGameAppService
{
    private readonly IGameRepository _games;
    public GameAppService(IGameRepository games) => _games = games;
    public IList<Game> SelectAll(bool includeInactive = false) => _games.GetAll(g => includeInactive || g.IsActive).ToList();
    public Game? GetById(int id) => _games.GetById(id);
    public void Create(Game game) { game.IsActive = true; _games.Add(game); }
    public bool Delete(int id) { var game = _games.GetById(id); if (game == null) return false; game.IsActive = false; _games.Edit(game); return true; }
    public bool Edit(Game game) { if (_games.GetById(game.Id) == null) return false; _games.Edit(game); return true; }
}
