using UTB.Casino.Domain.Entities;
namespace UTB.Casino.Application.Abstraction;
public interface IGameAppService
{
    IList<Game> SelectAll(bool includeInactive = false);
    Game? GetById(int id);
    void Create(Game game);
    bool Delete(int id);
    bool ToggleActive(int id);
    bool Edit(Game game);
}
