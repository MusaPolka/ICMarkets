using ICMarkets.Infrastructure.IntegrationTests.Fixtures;

namespace ICMarkets.Infrastructure.IntegrationTests.Persistence;

public class UnitOfWorkTests : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture _fixture;

    public UnitOfWorkTests(DatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldPersistChanges()
    {
        // Arrange
        using var context = _fixture.CreateContext();
        var unitOfWork = new UnitOfWork(context);

        var snapshot = BlockchainSnapshot.Create(
            NetworkType.ETH,
            12345678,
            "0xabc",
            DateTime.UtcNow,
            new NetworkHealth(8, 2500),
            "{}"
        );

        context.BlockchainSnapshots.Add(snapshot);

        // Act
        var result = await unitOfWork.CommitAsync();

        // Assert
        result.Should().BeGreaterThan(0);
        
        var savedSnapshot = await context.BlockchainSnapshots.FindAsync(snapshot.Id);
        savedSnapshot.Should().NotBeNull();
    }

    [Fact]
    public async Task SaveChangesAsync_WithMultipleChanges_ShouldReturnCorrectCount()
    {
        // Arrange
        using var context = _fixture.CreateContext();
        var unitOfWork = new UnitOfWork(context);

        var snapshot1 = BlockchainSnapshot.Create(
            NetworkType.BTC_MAIN, 800000, "0x1", DateTime.UtcNow,
            new NetworkHealth(5, 1000), "{}");

        var snapshot2 = BlockchainSnapshot.Create(
            NetworkType.ETH, 15000000, "0x2", DateTime.UtcNow,
            new NetworkHealth(10, 2000), "{}");

        context.BlockchainSnapshots.Add(snapshot1);
        context.BlockchainSnapshots.Add(snapshot2);

        // Act
        var result = await unitOfWork.CommitAsync();

        // Assert
        result.Should().Be(4);
        
        var count = await context.BlockchainSnapshots.CountAsync();
        count.Should().Be(2);
    }
}
