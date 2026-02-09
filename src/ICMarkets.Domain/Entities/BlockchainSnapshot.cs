using ICMarkets.Domain.Enums;
using ICMarkets.Domain.ValueObjects;

namespace ICMarkets.Domain.Entities;

public class BlockchainSnapshot : BaseEntity
{
    public NetworkType Network { get; private set; }
    public long Height { get; private set; }
    public string Hash { get; private set; } = string.Empty;
    public DateTime Time { get; private set; }
    public DateTime? ReceivedTime { get; private set; }
    public string PreviousHash { get; private set; } = string.Empty;
    public string PreviousUrl { get; private set; } = string.Empty;
    public string LatestUrl { get; private set; } = string.Empty;
    
    public NetworkHealth Health { get; private set; } = null!;
    public FeeData? Fees { get; private set; }
    public GasPrice? Gas { get; private set; }
    public ForkInfo? LastFork { get; private set; }
    
    public string RawJsonData { get; private set; } = string.Empty;

    private BlockchainSnapshot() { }

    public static BlockchainSnapshot Create(
        NetworkType network,
        long height,
        string hash,
        DateTime time,
        NetworkHealth health,
        string rawJson,
        DateTime? receivedTime = null,
        string previousHash = "",
        string previousUrl = "",
        string latestUrl = "",
        FeeData? fees = null,
        GasPrice? gas = null,
        ForkInfo? lastFork = null)
    {
        return new BlockchainSnapshot
        {
            Network = network,
            Height = height,
            Hash = hash,
            Time = time,
            ReceivedTime = receivedTime,
            PreviousHash = previousHash,
            PreviousUrl = previousUrl,
            LatestUrl = latestUrl,
            Health = health,
            Fees = fees,
            Gas = gas,
            LastFork = lastFork,
            RawJsonData = rawJson
        };
    }
}