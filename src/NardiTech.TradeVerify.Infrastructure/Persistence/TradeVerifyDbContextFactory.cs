using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace NardiTech.TradeVerify.Infrastructure.Persistence;

public sealed class TradeVerifyDbContextFactory : IDesignTimeDbContextFactory<TradeVerifyDbContext>
{
    public const string LocalConnectionString =
        "Server=localhost,1433;Database=TradeVerify;User Id=sa;Password=TradeVerify_Dev_Passw0rd!;TrustServerCertificate=True;Encrypt=True";

    public TradeVerifyDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<TradeVerifyDbContext>()
            .UseSqlServer(LocalConnectionString, sql => sql.MigrationsAssembly(typeof(TradeVerifyDbContext).Assembly.GetName().Name))
            .Options;
        return new TradeVerifyDbContext(options);
    }
}
