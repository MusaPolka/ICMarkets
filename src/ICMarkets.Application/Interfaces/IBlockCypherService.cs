using ICMarkets.Domain.Enums;

namespace ICMarkets.Application.Interfaces;

public interface IBlockCypherService
{
    /// <summary>
    /// Fetches and validates network data from BlockCypher API
    /// </summary>
    /// <exception cref="Domain.Exceptions.BlockchainDataValidationException">Thrown when chain validation fails</exception>
    Task<BlockCypherResponse> FetchNetworkDataAsync(NetworkType network, CancellationToken cancellationToken = default);
}

public record BlockCypherResponse
{
    public string Chain { get; init; } = string.Empty;
    public long Height { get; init; }
    public string Hash { get; init; } = string.Empty;
    public DateTime Time { get; init; }
    public DateTime? ReceivedTime { get; init; }
    public string? PreviousHash { get; init; }
    public string? PreviousUrl { get; init; }
    public string? LatestUrl { get; init; }
    public int PeerCount { get; init; }
    public int UnconfirmedCount { get; init; }
    public long? HighFeePerKb { get; init; }
    public long? MediumFeePerKb { get; init; }
    public long? LowFeePerKb { get; init; }
    public long? HighGasPrice { get; init; }
    public long? MediumGasPrice { get; init; }
    public long? LowGasPrice { get; init; }
    public long? LastForkHeight { get; init; }
    public string? LastForkHash { get; init; }
}