namespace ICMarkets.Domain.Exceptions;

/// <summary>
/// Thrown when an invalid network identifier is provided
/// </summary>
public class InvalidNetworkException(string network) : DomainException($"Invalid network: '{network}'. Supported networks are: ETH, DASH, BTC, BTC_TEST3, LTC.")
{
}