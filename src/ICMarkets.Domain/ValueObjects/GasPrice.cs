namespace ICMarkets.Domain.ValueObjects;

public record GasPrice
{
    public long? High { get; init; }
    public long? Medium { get; init; }
    public long? Low { get; init; }

    public GasPrice(long? high = null, long? medium = null, long? low = null)
    {
        High = high;
        Medium = medium;
        Low = low;
    }

    public bool HasGasData => High.HasValue || Medium.HasValue || Low.HasValue;
}