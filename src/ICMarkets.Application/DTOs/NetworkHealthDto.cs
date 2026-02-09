namespace ICMarkets.Application.DTOs;

public record NetworkHealthDto
{
    public int PeerCount { get; init; }
    public int UnconfirmedCount { get; init; }
    public double? PercentMined { get; init; }
}