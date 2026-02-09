using AutoMapper;
using Microsoft.Extensions.Logging;

namespace ICMarkets.Application.UnitTests.Commands;

public class FetchLatestSnapshotCommandHandlerTests
{
    private readonly Mock<IBlockchainSnapshotRepository> _repositoryMock;
    private readonly Mock<IBlockCypherService> _blockCypherServiceMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<ILogger<FetchLatestSnapshotCommandHandler>> _loggerMock;
    private readonly FetchLatestSnapshotCommandHandler _handler;

    public FetchLatestSnapshotCommandHandlerTests()
    {
        _repositoryMock = new Mock<IBlockchainSnapshotRepository>();
        _blockCypherServiceMock = new Mock<IBlockCypherService>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _mapperMock = new Mock<IMapper>();
        _loggerMock = new Mock<ILogger<FetchLatestSnapshotCommandHandler>>();

        _handler = new FetchLatestSnapshotCommandHandler(
            _blockCypherServiceMock.Object,
            _repositoryMock.Object,
            _unitOfWorkMock.Object,
            _mapperMock.Object,
            _loggerMock.Object
        );
    }

    [Fact]
    public async Task Handle_WithValidNetwork_ShouldFetchAndStoreSnapshot()
    {
        // Arrange
        var command = new FetchLatestSnapshotCommand(NetworkType.ETH);
        var blockCypherResponse = new BlockCypherResponse
        {
            Chain = "ETH.main",
            Height = 12345678,
            Hash = "0x1234567890abcdef",
            Time = DateTime.UtcNow,
            PreviousHash = "0xprevhash",
            PreviousUrl = "https://api.blockcypher.com/v1/eth/main/blocks/12345677",
            LatestUrl = "https://api.blockcypher.com/v1/eth/main",
            PeerCount = 8,
            UnconfirmedCount = 2500,
            HighFeePerKb = 50,
            MediumFeePerKb = 30,
            LowFeePerKb = 15,
            LastForkHeight = null,
            LastForkHash = null
        };

        var dto = new BlockchainSnapshotDto
        {
            Id = Guid.NewGuid(),
            Network = "ETH",
            Height = 12345678,
            Hash = "0x1234567890abcdef"
        };

        _blockCypherServiceMock
            .Setup(x => x.FetchNetworkDataAsync(NetworkType.ETH, It.IsAny<CancellationToken>()))
            .ReturnsAsync(blockCypherResponse);

        _repositoryMock
            .Setup(x => x.AddAsync(It.IsAny<BlockchainSnapshot>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock
            .Setup(x => x.CommitAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _mapperMock
            .Setup(x => x.Map<BlockchainSnapshotDto>(It.IsAny<BlockchainSnapshot>()))
            .Returns(dto);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Network.Should().Be("ETH");
        result.Height.Should().Be(12345678);
        result.Hash.Should().Be("0x1234567890abcdef");

        _blockCypherServiceMock.Verify(
            x => x.FetchNetworkDataAsync(NetworkType.ETH, It.IsAny<CancellationToken>()),
            Times.Once
        );

        _repositoryMock.Verify(
            x => x.AddAsync(It.IsAny<BlockchainSnapshot>(), It.IsAny<CancellationToken>()),
            Times.Once
        );

        _unitOfWorkMock.Verify(
            x => x.CommitAsync(It.IsAny<CancellationToken>()),
            Times.Once
        );
    }
}
