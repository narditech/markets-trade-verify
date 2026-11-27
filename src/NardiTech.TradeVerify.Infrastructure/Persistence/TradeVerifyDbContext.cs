using Microsoft.EntityFrameworkCore;
using NardiTech.TradeVerify.Domain;

namespace NardiTech.TradeVerify.Infrastructure.Persistence;

public sealed class TradeVerifyDbContext : DbContext
{
    public TradeVerifyDbContext(DbContextOptions<TradeVerifyDbContext> options) : base(options)
    {
    }

    public DbSet<Trade> Trades => Set<Trade>();

    public DbSet<Confirmation> Confirmations => Set<Confirmation>();

    public DbSet<MatchResult> MatchResults => Set<MatchResult>();

    public DbSet<BreakItem> Breaks => Set<BreakItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TradeVerifyDbContext).Assembly);
    }
}
