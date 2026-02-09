namespace ICMarkets.Domain.ValueObjects;

public record FeeData
{
    public long? HighFeePerKb { get; init; }
    public long? MediumFeePerKb { get; init; }
    public long? LowFeePerKb { get; init; }

    public FeeData(long? highFeePerKb = null, long? mediumFeePerKb = null, long? lowFeePerKb = null)
    {
        HighFeePerKb = highFeePerKb;
        MediumFeePerKb = mediumFeePerKb;
        LowFeePerKb = lowFeePerKb;
    }

    public bool HasFeeData => HighFeePerKb.HasValue || MediumFeePerKb.HasValue || LowFeePerKb.HasValue;
}