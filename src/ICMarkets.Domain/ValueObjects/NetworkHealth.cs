namespace ICMarkets.Domain.ValueObjects;

public record NetworkHealth
{
    public int PeerCount { get; init; }
    public int UnconfirmedCount { get; init; }
    public double? PercentMined { get; init; }

    public NetworkHealth(int peerCount, int unconfirmedCount, double? percentMined = null)
    {
        if (peerCount < 0)
            throw new ArgumentException("PeerCount cannot be negative", nameof(peerCount));
        if (unconfirmedCount < 0)
            throw new ArgumentException("UnconfirmedCount cannot be negative", nameof(unconfirmedCount));

        PeerCount = peerCount;
        UnconfirmedCount = unconfirmedCount;
        PercentMined = percentMined;
    }
}