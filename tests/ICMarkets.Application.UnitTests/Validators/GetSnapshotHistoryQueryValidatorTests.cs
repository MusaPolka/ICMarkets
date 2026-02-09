using FluentValidation.TestHelper;

namespace ICMarkets.Application.UnitTests.Validators;

public class GetSnapshotHistoryQueryValidatorTests
{
    private readonly GetSnapshotHistoryQueryValidator _validator;

    public GetSnapshotHistoryQueryValidatorTests()
    {
        _validator = new GetSnapshotHistoryQueryValidator();
    }

    [Fact]
    public void Validate_WithValidQuery_ShouldNotHaveErrors()
    {
        // Arrange
        var query = new GetSnapshotHistoryQuery(NetworkType.ETH, Skip: 0, Take: 20);

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WithNegativeSkip_ShouldHaveError()
    {
        // Arrange
        var query = new GetSnapshotHistoryQuery(NetworkType.ETH, Skip: -1, Take: 20);

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Skip);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(101)]
    public void Validate_WithInvalidTake_ShouldHaveError(int take)
    {
        // Arrange
        var query = new GetSnapshotHistoryQuery(NetworkType.ETH, Skip: 0, Take: take);

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Take);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(50)]
    [InlineData(100)]
    public void Validate_WithValidTake_ShouldNotHaveError(int take)
    {
        // Arrange
        var query = new GetSnapshotHistoryQuery(NetworkType.ETH, Skip: 0, Take: take);

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.Take);
    }
}
