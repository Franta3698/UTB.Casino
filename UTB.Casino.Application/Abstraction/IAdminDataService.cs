using UTB.Casino.Domain.Entities;
namespace UTB.Casino.Application.Abstraction;
public interface IAdminDataService
{
 IList<Account> Accounts(); Account? Account(int id); bool Save(Account value);
 IList<Bonus> Bonuses(); Bonus? Bonus(int id); bool Save(Bonus value); bool DeleteBonus(int id);
 IList<Transaction> Transactions(); Transaction? Transaction(int id); bool Save(Transaction value); bool DeleteTransaction(int id);
 IList<GameSession> Sessions(); GameSession? Session(int id); bool Save(GameSession value); bool DeleteSession(int id);
}
