using ICMarkets.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ICMarkets.Infrastructure.Persistence.Configurations;

public class BlockchainSnapshotConfiguration : IEntityTypeConfiguration<BlockchainSnapshot>
{
    public void Configure(EntityTypeBuilder<BlockchainSnapshot> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Network)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(x => x.Height)
            .IsRequired();

        builder.Property(x => x.Hash)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(x => x.Time)
            .IsRequired();

        builder.Property(x => x.PreviousHash)
            .HasMaxLength(256);

        builder.Property(x => x.RawJsonData)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.OwnsOne(x => x.Health, health =>
        {
            health.Property(h => h.PeerCount).HasColumnName("PeerCount");
            health.Property(h => h.UnconfirmedCount).HasColumnName("UnconfirmedCount");
            health.Property(h => h.PercentMined).HasColumnName("PercentMined");
        });

        builder.OwnsOne(x => x.Fees, fees =>
        {
            fees.Property(f => f.HighFeePerKb).HasColumnName("HighFeePerKb");
            fees.Property(f => f.MediumFeePerKb).HasColumnName("MediumFeePerKb");
            fees.Property(f => f.LowFeePerKb).HasColumnName("LowFeePerKb");
        });

        builder.OwnsOne(x => x.Gas, gas =>
        {
            gas.Property(g => g.High).HasColumnName("HighGasPrice");
            gas.Property(g => g.Medium).HasColumnName("MediumGasPrice");
            gas.Property(g => g.Low).HasColumnName("LowGasPrice");
        });

        builder.OwnsOne(x => x.LastFork, fork =>
        {
            fork.Property(f => f.Height).HasColumnName("LastForkHeight");
            fork.Property(f => f.Hash).HasColumnName("LastForkHash").HasMaxLength(256);
        });

        builder.HasIndex(x => new { x.Network, x.CreatedAt })
            .IsDescending(false, true);

        builder.HasIndex(x => x.Height);
        builder.HasIndex(x => x.Time);
    }
}