
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UTB.Casino.Domain.Entities;
using UTB.Casino.Infrastructure.Identity;

namespace UTB.Casino.Infrastructure.Database;

public class CasinoDbContext : IdentityDbContext<User, Role, int>
{
    public DbSet<Game> Games => Set<Game>();

    public DbSet<GameSession> GameSessions => Set<GameSession>();

    public DbSet<Account> Accounts => Set<Account>();

    public DbSet<Transaction> Transactions => Set<Transaction>();

    public DbSet<Bonus> Bonuses => Set<Bonus>();

    public CasinoDbContext(
        DbContextOptions<CasinoDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Account – User (vztah 1:1)
        modelBuilder.Entity<Account>()
            .HasIndex(account => account.UserId)
            .IsUnique();

        modelBuilder.Entity<Account>()
            .HasOne<User>()
            .WithOne(user => user.Account)
            .HasForeignKey<Account>(account => account.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Přesnost desetinných hodnot
        modelBuilder.Entity<Account>()
            .Property(account => account.Balance)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Game>()
            .Property(game => game.Cost)
            .HasPrecision(18, 2);

        modelBuilder.Entity<GameSession>()
            .Property(session => session.BetAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<GameSession>()
            .Property(session => session.Exchange)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Transaction>()
            .Property(transaction => transaction.Amount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Bonus>()
            .Property(bonus => bonus.Amount)
            .HasPrecision(18, 2);

        // Game – GameSession
        modelBuilder.Entity<GameSession>()
            .HasOne(session => session.Game)
            .WithMany(game => game.GameSessions)
            .HasForeignKey(session => session.GameId)
            .OnDelete(DeleteBehavior.Restrict);

        // Account – GameSession
        modelBuilder.Entity<GameSession>()
            .HasOne(session => session.Account)
            .WithMany(account => account.GameSessions)
            .HasForeignKey(session => session.AccountId);

        // Account – Transaction
        modelBuilder.Entity<Transaction>()
            .HasOne(transaction => transaction.Account)
            .WithMany(account => account.Transactions)
            .HasForeignKey(transaction => transaction.AccountId);

        // Account – Bonus
        modelBuilder.Entity<Bonus>()
            .HasOne(bonus => bonus.Account)
            .WithMany(account => account.Bonuses)
            .HasForeignKey(bonus => bonus.AccountId);
        
    }
}
