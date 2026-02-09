namespace ICMarkets.Application.DTOs;

public record GasPriceDto
{
    public long? High { get; init; }
    public long? Medium { get; init; }
    public long? Low { get; init; }
}