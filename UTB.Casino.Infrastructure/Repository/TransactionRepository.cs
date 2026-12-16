using UTB.Casino.Domain.Entities;
using UTB.Casino.Domain.Entities.Interfaces.Repository;
using UTB.Casino.Infrastructure.Database;
namespace UTB.Casino.Infrastructure.Repository;
public class TransactionRepository : Repository<Transaction, int>, ITransactionRepository
{ public TransactionRepository(CasinoDbContext context) : base(context) { } }
