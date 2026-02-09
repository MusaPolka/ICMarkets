namespace ICMarkets.Domain.ValueObjects;

public record ForkInfo
{
    public long Height { get; init; }
    public string Hash { get; init; }

    public ForkInfo(long height, string hash)
    {
        if (height < 0)
            throw new ArgumentException("Fork height cannot be negative", nameof(height));
        if (string.IsNullOrWhiteSpace(hash))
            throw new ArgumentException("Fork hash is required", nameof(hash));

        Height = height;
        Hash = hash;
    }
}