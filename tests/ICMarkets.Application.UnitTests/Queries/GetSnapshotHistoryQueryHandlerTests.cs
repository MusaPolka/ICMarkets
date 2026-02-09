using AutoMapper;
using Microsoft.Extensions.Logging;

namespace ICMarkets.Application.UnitTests.Queries;

public class GetSnapshotHistoryQueryHandlerTests
{
    private readonly Mock<IBlockchainSnapshotRepository> _repositoryMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<ILogger<GetSnapshotHistoryQueryHandler>> _loggerMock;
    private readonly GetSnapshotHistoryQueryHandler _handler;

    public GetSnapshotHistoryQueryHandlerTests()
    {
        _repositoryMock = new Mock<IBlockchainSnapshotRepository>();
        _mapperMock = new Mock<IMapper>();
        _loggerMock = new Mock<ILogger<GetSnapshotHistoryQueryHandler>>();
        _handler = new GetSnapshotHistoryQueryHandler(
            _repositoryMock.Object,
            _mapperMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidQuery_ShouldReturnPagedResults()
    {
        // Arrange
        var network = NetworkType.BTC_MAIN;
        var query = new GetSnapshotHistoryQuery(network, Skip: 0, Take: 10);

        var snapshots = new List<BlockchainSnapshot>
        {
            CreateTestSnapshot(network, 800001),
            CreateTestSnapshot(network, 800000),
            CreateTestSnapshot(network, 799999)
        };

        _repositoryMock
            .Setup(x => x.GetHistoryAsync(network, 0, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(snapshots);

        _repositoryMock
            .Setup(x => x.GetCountAsync(network, It.IsAny<CancellationToken>()))
            .ReturnsAsync(3);

        var dtos = new List<BlockchainSnapshotDto>
        {
            new() { Id = Guid.NewGuid(), Network = "BTC_MAIN", Height = 800001 },
            new() { Id = Guid.NewGuid(), Network = "BTC_MAIN", Height = 800000 },
            new() { Id = Guid.NewGuid(), Network = "BTC_MAIN", Height = 799999 }
        };

        _mapperMock
            .Setup(x => x.Map<IReadOnlyList<BlockchainSnapshotDto>>(It.IsAny<IReadOnlyList<BlockchainSnapshot>>()))
            .Returns(dtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().HaveCount(3);
        result.Pagination.TotalCount.Should().Be(3);

        _repositoryMock.Verify(
            x => x.GetHistoryAsync(network, 0, 10, It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_WithPagination_ShouldReturnCorrectPage()
    {
        // Arrange
        var network = NetworkType.ETH;
        var query = new GetSnapshotHistoryQuery(network, Skip: 20, Take: 10);

        var snapshots = new List<BlockchainSnapshot>
        {
            CreateTestSnapshot(network, 15000000)
        };

        _repositoryMock
            .Setup(x => x.GetHistoryAsync(network, 20, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(snapshots);

        _repositoryMock
            .Setup(x => x.GetCountAsync(network, It.IsAny<CancellationToken>()))
            .ReturnsAsync(50);

        var dtos = new List<BlockchainSnapshotDto>
        {
            new() { Id = Guid.NewGuid(), Network = "ETH", Height = 15000000 }
        };

        _mapperMock
            .Setup(x => x.Map<IReadOnlyList<BlockchainSnapshotDto>>(It.IsAny<IReadOnlyList<BlockchainSnapshot>>()))
            .Returns(dtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Items.Should().HaveCount(1);
        result.Pagination.TotalCount.Should().Be(50);
    }

    private static BlockchainSnapshot CreateTestSnapshot(NetworkType network, long height)
    {
        return BlockchainSnapshot.Create(
            network,
            height,
            $"0xhash{height}",
            DateTime.UtcNow,
            new NetworkHealth(8, 2000),
            "{\"test\":\"data\"}"
        );
    }
}
