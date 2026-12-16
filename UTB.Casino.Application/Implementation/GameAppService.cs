using UTB.Casino.Application.Abstraction;
using UTB.Casino.Domain.Entities;
using UTB.Casino.Domain.Entities.Interfaces.Repository;

namespace UTB.Casino.Application.Implementation;

public class GameAppService : IGameAppService
{
    private readonly IGameRepository _games;

    public GameAppService(IGameRepository games) => _games = games;

    public IList<Game> SelectAll(bool includeInactive = false) =>
        _games.GetAll(g => includeInactive || g.IsActive).OrderBy(g => g.Id).ToList();

    public Game? GetById(int id) => _games.GetById(id);

    public void Create(Game game)
    {
        game.IsActive = true;
        _games.Add(game);
    }

    public bool Delete(int id) => SetActive(id, false);

    public bool ToggleActive(int id)
    {
        var game = _games.GetById(id);
        return game != null && SetActive(id, !game.IsActive);
    }

    private bool SetActive(int id, bool isActive)
    {
        var game = _games.GetById(id);
        if (game == null) return false;
        game.IsActive = isActive;
        _games.Edit(game);
        return true;
    }

    public bool Edit(Game game)
    {
        // Načteme existující instanci, kterou už EF Core sleduje.
        // Nepředáváme do Update novou instanci se stejným primárním klíčem.
        var existingGame = _games.GetById(game.Id);
        if (existingGame == null)
        {
            return false;
        }

        // Přeneseme pouze hodnoty, které lze upravovat v administraci.
        existingGame.Name = game.Name;
        existingGame.Description = game.Description;
        existingGame.Cost = game.Cost;
        existingGame.Picture = game.Picture;
        existingGame.AltPicture = game.AltPicture;
        existingGame.IsActive = game.IsActive;

        _games.Edit(existingGame);
        return true;
    }
}
