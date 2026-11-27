using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using NardiTech.TradeVerify.Api.Middleware;
using NardiTech.TradeVerify.Application;
using NardiTech.TradeVerify.Application.Matching;
using NardiTech.TradeVerify.Infrastructure;
using NardiTech.TradeVerify.Infrastructure.Persistence;
using NardiTech.TradeVerify.Infrastructure.Seed;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);
    builder.Host.UseSerilog((context, configuration) =>
        configuration.ReadFrom.Configuration(context.Configuration)
            .Enrich.FromLogContext()
            .WriteTo.Console());

    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(builder.Configuration);
    builder.Services.AddProblemDetails();
    builder.Services.AddControllers()
        .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "Nardi Tech Trade Verification Lab API",
            Version = "v1",
            Description = "Portfolio lab for matching fictional trade bookings with counterparty confirmations. This is not a production trading system."
        });
    });
    builder.Services.AddHealthChecks()
        .AddDbContextCheck<TradeVerifyDbContext>("sqlserver", failureStatus: HealthStatus.Unhealthy, tags: ["ready"]);
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("desk", policy =>
            policy.WithOrigins("http://localhost:5173", "http://localhost:8088")
                .AllowAnyHeader()
                .AllowAnyMethod());
    });

    var app = builder.Build();
    _ = app.Services.GetRequiredService<IOptions<MatchingOptions>>().Value.ToTolerances();
    await MigrateAndSeedAsync(app);

    app.UseMiddleware<ExceptionHandlingMiddleware>();
    app.UseSerilogRequestLogging();
    app.UseCors("desk");
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Trade verification lab v1");
        options.DocumentTitle = "Nardi Tech Trade Verification Lab";
    });
    app.MapControllers();
    app.MapHealthChecks("/health", new HealthCheckOptions
    {
        Predicate = check => !check.Tags.Contains("ready")
    });
    app.MapHealthChecks("/health/ready", new HealthCheckOptions
    {
        Predicate = check => check.Tags.Contains("ready")
    });

    Log.Information("Trade event publisher: {MessagingProvider}", app.Configuration["Messaging:Provider"] ?? "InMemory");
    app.Run();
}
catch (Exception exception)
{
    Log.Fatal(exception, "Trade verification API terminated");
    throw;
}
finally
{
    await Log.CloseAndFlushAsync();
}

static async Task MigrateAndSeedAsync(WebApplication app)
{
    if (app.Environment.IsEnvironment("Testing"))
    {
        return;
    }

    const int attempts = 10;
    for (var attempt = 1; attempt <= attempts; attempt++)
    {
        try
        {
            await using var scope = app.Services.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<TradeVerifyDbContext>();
            await db.Database.MigrateAsync();
            if (app.Configuration.GetValue("Seed:Enabled", false))
            {
                await SampleDeskSeeder.SeedAsync(scope.ServiceProvider, CancellationToken.None);
            }

            return;
        }
        catch (Exception exception) when (attempt < attempts)
        {
            Log.Warning(exception, "Database migration attempt {Attempt} failed; retrying", attempt);
            await Task.Delay(TimeSpan.FromSeconds(3));
        }
    }
}

public partial class Program
{
}
