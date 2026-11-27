using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using NardiTech.TradeVerify.Application.Confirmations;
using NardiTech.TradeVerify.Application.Reconciliation;
using NardiTech.TradeVerify.Application.Trades;

namespace NardiTech.TradeVerify.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<Validation.BookTradeValidator>();
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<ITradeBookingService, TradeBookingService>();
        services.AddScoped<ITradeLifecycleService, TradeLifecycleService>();
        services.AddScoped<IConfirmationService, ConfirmationService>();
        services.AddScoped<IMatchingService, MatchingService>();
        services.AddScoped<IReconciliationQueryService, ReconciliationQueryService>();
        services.AddScoped<IBreakWorkflowService, BreakWorkflowService>();
        return services;
    }
}
