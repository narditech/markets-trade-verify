using Microsoft.Extensions.DependencyInjection;
using NardiTech.TradeVerify.Application;
using NardiTech.TradeVerify.Application.Abstractions;
using NardiTech.TradeVerify.Application.Confirmations;
using NardiTech.TradeVerify.Application.Trades;

namespace NardiTech.TradeVerify.Infrastructure.Seed;

public static class SampleDeskSeeder
{
    public static async Task SeedAsync(IServiceProvider services, CancellationToken cancellationToken)
    {
        var trades = services.GetRequiredService<ITradeRepository>();
        if ((await trades.ListAsync(cancellationToken)).Count > 0)
        {
            return;
        }

        var booking = services.GetRequiredService<ITradeBookingService>();
        var confirmations = services.GetRequiredService<IConfirmationService>();

        foreach (var command in SampleDesk.Bookings)
        {
            await booking.BookAsync(command, cancellationToken);
        }

        foreach (var command in SampleDesk.Confirmations)
        {
            await confirmations.ReceiveAsync(command, cancellationToken);
        }
    }
}
