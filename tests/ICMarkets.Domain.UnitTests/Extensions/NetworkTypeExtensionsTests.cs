using ICMarkets.Domain.Extensions;

namespace ICMarkets.Domain.UnitTests.Extensions;

public class NetworkTypeExtensionsTests
{
    [Theory]
    [InlineData("eth", NetworkType.ETH)]
    [InlineData("ETH", NetworkType.ETH)]
    [InlineData("dash", NetworkType.DASH)]
    [InlineData("btc", NetworkType.BTC_MAIN)]
    [InlineData("btc_test3", NetworkType.BTC_TEST3)]
    [InlineData("ltc", NetworkType.LTC)]
    public void TryParse_WithValidNetwork_ShouldReturnTrue(string input, NetworkType expected)
    {
        // Act
        var result = NetworkTypeExtensions.TryParse(input, out var networkType);

        // Assert
        result.Should().BeTrue();
        networkType.Should().Be(expected);
    }

    [Theory]
    [InlineData("invalid")]
    [InlineData("")]
    [InlineData("xrp")]
    public void TryParse_WithInvalidNetwork_ShouldReturnFalse(string input)
    {
        // Act
        var result = NetworkTypeExtensions.TryParse(input, out var networkType);

        // Assert
        result.Should().BeFalse();
        networkType.Should().Be(default(NetworkType));
    }
}
