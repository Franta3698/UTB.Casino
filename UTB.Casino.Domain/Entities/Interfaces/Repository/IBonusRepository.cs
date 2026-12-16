using UTB.Casino.Domain.Entities;

namespace UTB.Casino.Domain.Entities.Interfaces.Repository;

public interface IBonusRepository : IRepository<Bonus, int>
{
    IEnumerable<Bonus> GetAvailableForUser(int userId);

    bool Redeem(int bonusId, int userId);
}
