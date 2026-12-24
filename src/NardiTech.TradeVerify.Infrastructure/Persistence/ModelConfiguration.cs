using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NardiTech.TradeVerify.Domain;

namespace NardiTech.TradeVerify.Infrastructure.Persistence;

internal sealed class TradeConfiguration : IEntityTypeConfiguration<Trade>
{
    public void Configure(EntityTypeBuilder<Trade> builder)
    {
        builder.ToTable("Trades");
        builder.HasKey(trade => trade.Id);
        builder.Property(trade => trade.TradeReference).HasMaxLength(TradeReferenceRules.MaxLength).IsRequired();
        builder.HasIndex(trade => trade.TradeReference).IsUnique();
        builder.Property(trade => trade.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(trade => trade.BookedAt).IsRequired();
        // Every status change sets UpdatedAt, so it doubles as the row version.
        builder.Property(trade => trade.UpdatedAt).IsRequired().IsConcurrencyToken();
        EconomicsColumns.Configure(builder.OwnsOne(trade => trade.Economics));
        builder.Navigation(trade => trade.Economics).IsRequired();
    }
}

internal sealed class ConfirmationConfiguration : IEntityTypeConfiguration<Confirmation>
{
    public void Configure(EntityTypeBuilder<Confirmation> builder)
    {
        builder.ToTable("Confirmations");
        builder.HasKey(confirmation => confirmation.Id);
        builder.Property(confirmation => confirmation.ConfirmationReference).HasMaxLength(TradeReferenceRules.MaxLength).IsRequired();
        builder.HasIndex(confirmation => confirmation.ConfirmationReference).IsUnique();
        builder.Property(confirmation => confirmation.TradeReference).HasMaxLength(TradeReferenceRules.MaxLength).IsRequired();
        builder.HasIndex(confirmation => confirmation.TradeReference);
        builder.Property(confirmation => confirmation.ReceivedAt).IsRequired();
        EconomicsColumns.Configure(builder.OwnsOne(confirmation => confirmation.Economics));
        builder.Navigation(confirmation => confirmation.Economics).IsRequired();
    }
}

internal sealed class MatchResultConfiguration : IEntityTypeConfiguration<MatchResult>
{
    public void Configure(EntityTypeBuilder<MatchResult> builder)
    {
        builder.ToTable("MatchResults");
        builder.HasKey(match => match.Id);
        builder.Property(match => match.Outcome).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(match => match.PriceAbsoluteTolerance).HasPrecision(18, 8);
        builder.Property(match => match.NotionalAbsoluteTolerance).HasPrecision(18, 2);
        builder.Property(match => match.NotionalRelativeTolerance).HasPrecision(9, 8);
        builder.Property(match => match.ComparedAt).IsRequired();
        builder.HasIndex(match => match.TradeId);
        builder.HasOne<Trade>()
            .WithMany()
            .HasForeignKey(match => match.TradeId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Confirmation>()
            .WithMany()
            .HasForeignKey(match => match.ConfirmationId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

internal sealed class BreakItemConfiguration : IEntityTypeConfiguration<BreakItem>
{
    public void Configure(EntityTypeBuilder<BreakItem> builder)
    {
        builder.ToTable("Breaks");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.Field).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(item => item.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(item => item.BookedValue).HasMaxLength(200).IsRequired();
        builder.Property(item => item.ConfirmedValue).HasMaxLength(200).IsRequired();
        builder.Property(item => item.DetectedAt).IsRequired();
        builder.HasIndex(item => new { item.TradeId, item.Status });
        builder.HasOne<Trade>()
            .WithMany()
            .HasForeignKey(item => item.TradeId)
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<MatchResult>()
            .WithMany()
            .HasForeignKey(item => item.MatchResultId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Confirmation>()
            .WithMany()
            .HasForeignKey(item => item.ConfirmationId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

internal static class EconomicsColumns
{
    public static void Configure<TOwner>(OwnedNavigationBuilder<TOwner, TradeEconomics> economics)
        where TOwner : class
    {
        economics.Property(item => item.ProductType).HasConversion<string>().HasMaxLength(32).HasColumnName("ProductType").IsRequired();
        economics.Property(item => item.Direction).HasConversion<string>().HasMaxLength(16).HasColumnName("Direction").IsRequired();
        economics.Property(item => item.CounterpartyName).HasMaxLength(120).HasColumnName("CounterpartyName").IsRequired();
        economics.Property(item => item.Underlying).HasMaxLength(80).HasColumnName("Underlying").IsRequired();
        economics.Property(item => item.Notional).HasPrecision(18, 2).HasColumnName("Notional").IsRequired();
        economics.Property(item => item.Currency).HasMaxLength(3).HasColumnName("Currency").IsRequired();
        economics.Property(item => item.Price).HasPrecision(18, 8).HasColumnName("Price").IsRequired();
        economics.Property(item => item.TradeDate).HasColumnName("TradeDate").IsRequired();
        economics.Property(item => item.ValueDate).HasColumnName("ValueDate").IsRequired();
        economics.Property(item => item.MaturityDate).HasColumnName("MaturityDate");
    }
}
