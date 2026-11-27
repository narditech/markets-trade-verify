using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NardiTech.TradeVerify.Application.Abstractions;
using NardiTech.TradeVerify.Application.Matching;
using NardiTech.TradeVerify.Infrastructure.Messaging;
using NardiTech.TradeVerify.Infrastructure.Persistence;

namespace NardiTech.TradeVerify.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        var connectionString = configuration.GetConnectionString("TradeVerify");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Connection string 'TradeVerify' is required.");
        }

        services.AddDbContext<TradeVerifyDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
                sql.MigrationsAssembly(typeof(TradeVerifyDbContext).Assembly.GetName().Name)));

        services.Configure<MatchingOptions>(configuration.GetSection(MatchingOptions.SectionName));
        services.Configure<MessagingOptions>(configuration.GetSection(MessagingOptions.SectionName));

        services.AddScoped<ITradeRepository, TradeRepository>();
        services.AddScoped<IConfirmationRepository, ConfirmationRepository>();
        services.AddScoped<IReconciliationStore, ReconciliationStore>();
        services.AddScoped<IReconciliationReadStore, ReconciliationReadStore>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        var messaging = configuration.GetSection(MessagingOptions.SectionName);
        var provider = messaging["Provider"] ?? "InMemory";
        if (provider.Equals("ServiceBus", StringComparison.OrdinalIgnoreCase))
        {
            if (string.IsNullOrWhiteSpace(messaging["ConnectionString"]))
            {
                throw new InvalidOperationException("Messaging:ConnectionString is required when Messaging:Provider is ServiceBus.");
            }

            services.AddSingleton<ITradeEventPublisher, ServiceBusTradeEventPublisher>();
        }
        else if (provider.Equals("InMemory", StringComparison.OrdinalIgnoreCase))
        {
            services.AddSingleton<InMemoryTradeEventPublisher>();
            services.AddSingleton<ITradeEventPublisher>(sp => sp.GetRequiredService<InMemoryTradeEventPublisher>());
            services.AddSingleton<IPublishedTradeEventLog>(sp => sp.GetRequiredService<InMemoryTradeEventPublisher>());
        }
        else
        {
            throw new InvalidOperationException($"Unknown Messaging:Provider '{provider}'. Use InMemory or ServiceBus.");
        }

        return services;
    }
}
