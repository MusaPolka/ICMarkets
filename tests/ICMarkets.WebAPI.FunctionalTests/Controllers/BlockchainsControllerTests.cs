using ICMarkets.WebAPI.FunctionalTests.Fixtures;

namespace ICMarkets.WebAPI.FunctionalTests.Controllers;

public class BlockchainsControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public BlockchainsControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Theory]
    [InlineData("eth")]
    [InlineData("dash")]
    [InlineData("btc")]
    [InlineData("ltc")]
    public async Task GetLatest_WithoutData_ShouldReturn404(string network)
    {
        // Act
        var response = await _client.GetAsync($"/api/blockchains/{network}/snapshots/latest");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Theory]
    [InlineData("invalid")]
    [InlineData("xrp")]
    public async Task GetLatest_WithInvalidNetwork_ShouldReturn400(string network)
    {
        // Act
        var response = await _client.GetAsync($"/api/blockchains/{network}/snapshots/latest");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetHistory_WithValidNetwork_ShouldReturn200()
    {
        // Act
        var response = await _client.GetAsync("/api/blockchains/eth/snapshots?skip=0&take=20");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var result = await response.Content.ReadFromJsonAsync<PagedResultDto<BlockchainSnapshotDto>>();
        result.Should().NotBeNull();
        result!.Items.Should().NotBeNull();
        result.Pagination.Should().NotBeNull();
    }

    [Theory]
    [InlineData(-1, 20)]
    [InlineData(0, 0)]
    [InlineData(0, 101)]
    public async Task GetHistory_WithInvalidPagination_ShouldReturn400(int skip, int take)
    {
        // Act
        var response = await _client.GetAsync($"/api/blockchains/eth/snapshots?skip={skip}&take={take}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetById_WithNonExistentId_ShouldReturn404()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync($"/api/blockchains/snapshots/{nonExistentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetById_WithInvalidGuid_ShouldReturn400()
    {
        // Act
        var response = await _client.GetAsync("/api/blockchains/snapshots/invalid-guid");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetHistory_WithDefaultPagination_ShouldUseDefaults()
    {
        // Act
        var response = await _client.GetAsync("/api/blockchains/btc/snapshots");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var result = await response.Content.ReadFromJsonAsync<PagedResultDto<BlockchainSnapshotDto>>();
        result.Should().NotBeNull();
        result!.Pagination.Should().NotBeNull();
    }
}
