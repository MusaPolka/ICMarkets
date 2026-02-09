namespace ICMarkets.Domain.UnitTests.ValueObjects;

public class FeeDataTests
{
    [Fact]
    public void Constructor_WithValidFees_ShouldCreateFeeData()
    {
        // Arrange
        var high = 100L;
        var medium = 50L;
        var low = 25L;

        // Act
        var feeData = new FeeData(high, medium, low);

        // Assert
        feeData.Should().NotBeNull();
        feeData.HighFeePerKb.Should().Be(high);
        feeData.MediumFeePerKb.Should().Be(medium);
        feeData.LowFeePerKb.Should().Be(low);
    }

    [Fact]
    public void Constructor_WithNullValues_ShouldAllowNulls()
    {
        // Act
        var feeData = new FeeData(null, null, null);

        // Assert
        feeData.HasFeeData.Should().BeFalse();
    }
}
