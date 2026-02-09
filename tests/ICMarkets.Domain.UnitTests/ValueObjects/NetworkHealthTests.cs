namespace ICMarkets.Domain.UnitTests.ValueObjects;

public class NetworkHealthTests
{
    [Fact]
    public void Constructor_WithValidValues_ShouldCreateNetworkHealth()
    {
        // Arrange
        var peerCount = 10;
        var unconfirmedCount = 5000;

        // Act
        var health = new NetworkHealth(peerCount, unconfirmedCount);

        // Assert
        health.Should().NotBeNull();
        health.PeerCount.Should().Be(peerCount);
        health.UnconfirmedCount.Should().Be(unconfirmedCount);
    }

    [Theory]
    [InlineData(-1, 100)]
    [InlineData(0, -1)]
    [InlineData(-5, -10)]
    public void Constructor_WithNegativeValues_ShouldThrowException(int peerCount, int unconfirmedCount)
    {
        // Act
        var act = () => new NetworkHealth(peerCount, unconfirmedCount);

        // Assert
        act.Should().Throw<ArgumentException>();
    }
}
