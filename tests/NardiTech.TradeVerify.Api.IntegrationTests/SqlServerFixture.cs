using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NardiTech.TradeVerify.Infrastructure.Persistence;
using Testcontainers.MsSql;

namespace NardiTech.TradeVerify.Api.IntegrationTests;

public sealed class SqlServerFixture : IAsyncLifetime
{
    private readonly MsSqlContainer _container = new MsSqlBuilder()
        .WithImage("mcr.microsoft.com/mssql/server:2022-latest")
        .WithEnvironment("MSSQL_MEMORY_LIMIT_MB", "2048")
        .Build();

    public string ConnectionString { get; private set; } = "";

    public async Task InitializeAsync()
    {
        await _container.StartAsync();
        var builder = new SqlConnectionStringBuilder(_container.GetConnectionString())
        {
            InitialCatalog = "TradeVerify",
            TrustServerCertificate = true,
            Encrypt = true
        };
        ConnectionString = builder.ConnectionString;

        var options = new DbContextOptionsBuilder<TradeVerifyDbContext>()
            .UseSqlServer(ConnectionString)
            .Options;
        await using var db = new TradeVerifyDbContext(options);
        await db.Database.MigrateAsync();
    }

    public async Task DisposeAsync() => await _container.DisposeAsync();
}

[CollectionDefinition(Name)]
public sealed class SqlServerCollection : ICollectionFixture<SqlServerFixture>
{
    public const string Name = "sqlserver";
}
