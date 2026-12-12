using UTB.Casino.Domain.Entities;
using UTB.Casino.Domain.Entities.Interfaces.Repository;
using UTB.Casino.Infrastructure.Database;
namespace UTB.Casino.Infrastructure.Repository;
public class BonusRepository : Repository<Bonus, int>, IBonusRepository
{ public BonusRepository(CasinoDbContext context) : base(context) { } }
