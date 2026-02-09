using ICMarkets.Infrastructure.IntegrationTests.Fixtures;
using ICMarkets.Infrastructure.Persistence.Repositories;

namespace ICMarkets.Infrastructure.IntegrationTests.Repositories;

public class BlockchainSnapshotRepositoryTests : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture _fixture;

    public BlockchainSnapshotRepositoryTests(DatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task AddAsync_ShouldAddSnapshotToDatabase()
    {
        // Arrange
        using var context = _fixture.CreateContext();
        var repository = new BlockchainSnapshotRepository(context);
        
        var snapshot = BlockchainSnapshot.Create(
            NetworkType.ETH,
            12345678,
            "0x1234567890abcdef",
            DateTime.UtcNow,
            new NetworkHealth(8, 2500),
            "{\"name\":\"ETH.main\"}"
        );

        // Act
        await repository.AddAsync(snapshot);
        await context.SaveChangesAsync();

        // Assert
        var savedSnapshot = await context.BlockchainSnapshots.FindAsync(snapshot.Id);
        savedSnapshot.Should().NotBeNull();
        savedSnapshot!.Network.Should().Be(NetworkType.ETH);
        savedSnapshot.Height.Should().Be(12345678);
        savedSnapshot.Hash.Should().Be("0x1234567890abcdef");
    }

    [Fact]
    public async Task GetByIdAsync_WithExistingId_ShouldReturnSnapshot()
    {
        // Arrange
        using var context = _fixture.CreateContext();
        var repository = new BlockchainSnapshotRepository(context);
        
        var snapshot = BlockchainSnapshot.Create(
            NetworkType.BTC_MAIN,
            800000,
            "0xabc",
            DateTime.UtcNow,
            new NetworkHealth(10, 1000),
            "{}"
        );

        await repository.AddAsync(snapshot);
        await context.SaveChangesAsync();

        // Act
        var result = await repository.GetByIdAsync(snapshot.Id);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(snapshot.Id);
        result.Network.Should().Be(NetworkType.BTC_MAIN);
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistingId_ShouldReturnNull()
    {
        // Arrange
        using var context = _fixture.CreateContext();
        var repository = new BlockchainSnapshotRepository(context);

        // Act
        var result = await repository.GetByIdAsync(Guid.NewGuid());

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetHistoryAsync_ShouldReturnSnapshotsOrderedByCreatedAtDescending()
    {
        // Arrange
        using var context = _fixture.CreateContext();
        var repository = new BlockchainSnapshotRepository(context);

        var snapshot1 = BlockchainSnapshot.Create(
            NetworkType.ETH,
            100,
            "0x100",
            DateTime.UtcNow.AddMinutes(-10),
            new NetworkHealth(5, 500),
            "{}"
        );

        await Task.Delay(10);

        var snapshot2 = BlockchainSnapshot.Create(
            NetworkType.ETH,
            101,
            "0x101",
            DateTime.UtcNow.AddMinutes(-5),
            new NetworkHealth(6, 600),
            "{}"
        );

        await Task.Delay(10);

        var snapshot3 = BlockchainSnapshot.Create(
            NetworkType.ETH,
            102,
            "0x102",
            DateTime.UtcNow,
            new NetworkHealth(7, 700),
            "{}"
        );

        await repository.AddAsync(snapshot1);
        await repository.AddAsync(snapshot2);
        await repository.AddAsync(snapshot3);
        await context.SaveChangesAsync();

        // Act
        var results = await repository.GetHistoryAsync(NetworkType.ETH, 0, 10);

        // Assert
        results.Should().HaveCount(3);
        results[0].Height.Should().Be(102);
        results[1].Height.Should().Be(101);
        results[2].Height.Should().Be(100);
    }

    [Fact]
    public async Task GetHistoryAsync_WithPagination_ShouldReturnCorrectPage()
    {
        // Arrange
        using var context = _fixture.CreateContext();
        var repository = new BlockchainSnapshotRepository(context);

        for (int i = 0; i < 5; i++)
        {
            var snapshot = BlockchainSnapshot.Create(
                NetworkType.DASH,
                1000 + i,
                $"0x{i}",
                DateTime.UtcNow.AddMinutes(-i),
                new NetworkHealth(5, 500),
                "{}"
            );
            await repository.AddAsync(snapshot);
            await Task.Delay(10);
        }

        await context.SaveChangesAsync();

        // Act
        var firstPage = await repository.GetHistoryAsync(NetworkType.DASH, 0, 2);
        var secondPage = await repository.GetHistoryAsync(NetworkType.DASH, 2, 2);

        // Assert
        firstPage.Should().HaveCount(2);
        secondPage.Should().HaveCount(2);
        firstPage[0].Height.Should().Be(1004);
        firstPage[1].Height.Should().Be(1003);
        secondPage[0].Height.Should().Be(1002);
        secondPage[1].Height.Should().Be(1001);
    }

    [Fact]
    public async Task GetCountAsync_ShouldReturnCorrectCount()
    {
        // Arrange
        using var context = _fixture.CreateContext();
        var repository = new BlockchainSnapshotRepository(context);

        for (int i = 0; i < 3; i++)
        {
            await repository.AddAsync(BlockchainSnapshot.Create(
                NetworkType.LTC,
                2000 + i,
                $"0x{i}",
                DateTime.UtcNow,
                new NetworkHealth(5, 500),
                "{}"
            ));
        }

        await context.SaveChangesAsync();

        // Act
        var count = await repository.GetCountAsync(NetworkType.LTC);

        // Assert
        count.Should().Be(3);
    }

    [Fact]
    public async Task GetHistoryAsync_WithDifferentNetworks_ShouldOnlyReturnMatchingNetwork()
    {
        // Arrange
        using var context = _fixture.CreateContext();
        var repository = new BlockchainSnapshotRepository(context);

        await repository.AddAsync(BlockchainSnapshot.Create(
            NetworkType.ETH, 100, "0x1", DateTime.UtcNow,
            new NetworkHealth(5, 500), "{}"));

        await repository.AddAsync(BlockchainSnapshot.Create(
            NetworkType.BTC_MAIN, 200, "0x2", DateTime.UtcNow,
            new NetworkHealth(5, 500), "{}"));

        await repository.AddAsync(BlockchainSnapshot.Create(
            NetworkType.ETH, 101, "0x3", DateTime.UtcNow,
            new NetworkHealth(5, 500), "{}"));

        await context.SaveChangesAsync();

        // Act
        var ethSnapshots = await repository.GetHistoryAsync(NetworkType.ETH, 0, 10);

        // Assert
        ethSnapshots.Should().HaveCount(2);
        ethSnapshots.Should().AllSatisfy(s => s.Network.Should().Be(NetworkType.ETH));
    }
}
