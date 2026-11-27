using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NardiTech.TradeVerify.Application.Abstractions;
using NardiTech.TradeVerify.Infrastructure;
using NardiTech.TradeVerify.Infrastructure.Messaging;

namespace NardiTech.TradeVerify.Api.IntegrationTests;

public sealed class MessagingRegistrationTests
{
    [Fact]
    public void InMemory_provider_registers_the_in_memory_publisher_and_event_log()
    {
        using var provider = Build(new Dictionary<string, string?>
        {
            ["ConnectionStrings:TradeVerify"] = "Server=localhost;Database=TradeVerify;User Id=sa;Password=x;TrustServerCertificate=True",
            ["Messaging:Provider"] = "InMemory"
        });

        var publisher = provider.GetRequiredService<ITradeEventPublisher>();

        Assert.IsType<InMemoryTradeEventPublisher>(publisher);
        Assert.NotNull(provider.GetService<IPublishedTradeEventLog>());
    }

    [Fact]
    public void ServiceBus_provider_requires_a_connection_string()
    {
        var exception = Assert.Throws<InvalidOperationException>(() => Build(new Dictionary<string, string?>
        {
            ["ConnectionStrings:TradeVerify"] = "Server=localhost;Database=TradeVerify;User Id=sa;Password=x;TrustServerCertificate=True",
            ["Messaging:Provider"] = "ServiceBus",
            ["Messaging:ConnectionString"] = ""
        }));

        Assert.Contains("ConnectionString", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Unknown_provider_is_rejected()
    {
        var exception = Assert.Throws<InvalidOperationException>(() => Build(new Dictionary<string, string?>
        {
            ["ConnectionStrings:TradeVerify"] = "Server=localhost;Database=TradeVerify;User Id=sa;Password=x;TrustServerCertificate=True",
            ["Messaging:Provider"] = "pigeon"
        }));

        Assert.Contains("pigeon", exception.Message, StringComparison.Ordinal);
    }

    private static ServiceProvider Build(Dictionary<string, string?> settings)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
        services.AddInfrastructure(configuration);
        return services.BuildServiceProvider();
    }
}
