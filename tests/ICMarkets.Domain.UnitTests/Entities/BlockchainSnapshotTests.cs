namespace ICMarkets.Domain.UnitTests.Entities;

public class BlockchainSnapshotTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateSnapshot()
    {
        // Arrange
        var network = NetworkType.ETH;
        var height = 12345678L;
        var hash = "0x1234567890abcdef";
        var time = DateTime.UtcNow;
        var health = new NetworkHealth(8, 2500);
        var rawJson = "{\"name\":\"ETH.main\"}";

        // Act
        var snapshot = BlockchainSnapshot.Create(
            network,
            height,
            hash,
            time,
            health,
            rawJson
        );

        // Assert
        snapshot.Should().NotBeNull();
        snapshot.Network.Should().Be(network);
        snapshot.Height.Should().Be(height);
        snapshot.Hash.Should().Be(hash);
        snapshot.Time.Should().Be(time);
        snapshot.Health.Should().Be(health);
        snapshot.RawJsonData.Should().Be(rawJson);
        snapshot.Id.Should().NotBe(Guid.Empty);
        snapshot.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Create_WithFeeData_ShouldStoreFees()
    {
        // Arrange
        var fees = new FeeData(50, 30, 15);
        var health = new NetworkHealth(5, 1000);

        // Act
        var snapshot = BlockchainSnapshot.Create(
            NetworkType.BTC_MAIN,
            800000,
            "0xabc",
            DateTime.UtcNow,
            health,
            "{}",
            fees: fees
        );

        // Assert
        snapshot.Fees.Should().NotBeNull();
        snapshot.Fees.Should().Be(fees);
    }

    [Fact]
    public void Create_WithGasPrice_ShouldStoreGas()
    {
        // Arrange
        var gas = new GasPrice(21000, 25000, 30000);
        var health = new NetworkHealth(10, 3000);

        // Act
        var snapshot = BlockchainSnapshot.Create(
            NetworkType.ETH,
            15000000,
            "0xdef",
            DateTime.UtcNow,
            health,
            "{}",
            gas: gas
        );

        // Assert
        snapshot.Gas.Should().NotBeNull();
        snapshot.Gas.Should().Be(gas);
    }
}
