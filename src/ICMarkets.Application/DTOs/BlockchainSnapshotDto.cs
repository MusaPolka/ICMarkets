namespace ICMarkets.Application.DTOs;

/// <summary>
/// Blockchain snapshot data transfer object
/// </summary>
public record BlockchainSnapshotDto
{
    /// <summary>
    /// Unique identifier of the snapshot
    /// </summary>
    public Guid Id { get; init; }
    
    /// <summary>
    /// Network enum value (e.g., "BTC_MAIN", "ETH")
    /// </summary>
    public string Network { get; init; } = string.Empty;
    
    /// <summary>
    /// Human-readable network name (e.g., "Bitcoin", "Ethereum")
    /// </summary>
    public string NetworkName { get; init; } = string.Empty;
    
    /// <summary>
    /// Block height
    /// </summary>
    public long Height { get; init; }
    
    /// <summary>
    /// Block hash
    /// </summary>
    public string Hash { get; init; } = string.Empty;
    
    /// <summary>
    /// Block timestamp from blockchain
    /// </summary>
    public DateTime Time { get; init; }
    
    /// <summary>
    /// When BlockCypher received the block (optional)
    /// </summary>
    public DateTime? ReceivedTime { get; init; }
    
    /// <summary>
    /// Previous block hash
    /// </summary>
    public string PreviousHash { get; init; } = string.Empty;
    
    /// <summary>
    /// Network health metrics
    /// </summary>
    public NetworkHealthDto Health { get; init; } = null!;
    
    /// <summary>
    /// Fee data (Bitcoin, Litecoin, Dash only)
    /// </summary>
    public FeeDataDto? Fees { get; init; }
    
    /// <summary>
    /// Gas price data (Ethereum only)
    /// </summary>
    public GasPriceDto? Gas { get; init; }
    
    /// <summary>
    /// When this snapshot was created in our database
    /// </summary>
    public DateTime CreatedAt { get; init; }
}