using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NardiTech.TradeVerify.Infrastructure.Persistence;

namespace NardiTech.TradeVerify.Api.IntegrationTests;

public sealed class TradeVerifyApiFactory : WebApplicationFactory<Program>
{
    private readonly string _connectionString;

    public TradeVerifyApiFactory(string connectionString)
    {
        _connectionString = connectionString;
        // CreateBuilder reads environment variables after appsettings, so this wins over the local default.
        Environment.SetEnvironmentVariable("ConnectionStrings__TradeVerify", connectionString);
        Environment.SetEnvironmentVariable("Messaging__Provider", "InMemory");
        Environment.SetEnvironmentVariable("Seed__Enabled", "false");
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<TradeVerifyDbContext>>();
            services.RemoveAll<TradeVerifyDbContext>();
            services.AddDbContext<TradeVerifyDbContext>(options => options.UseSqlServer(_connectionString));
        });
    }
}
