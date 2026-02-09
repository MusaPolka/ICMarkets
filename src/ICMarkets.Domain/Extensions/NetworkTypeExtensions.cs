using ICMarkets.Domain.Enums;

namespace ICMarkets.Domain.Extensions;

public static class NetworkTypeExtensions
{
    /// <summary>
    /// Maps enum to human-readable display name (pure domain concept)
    /// </summary>
    public static string ToDisplayName(this NetworkType network)
    {
        return network switch
        {
            NetworkType.ETH => "Ethereum",
            NetworkType.DASH => "Dash",
            NetworkType.BTC_MAIN => "Bitcoin",
            NetworkType.BTC_TEST3 => "Bitcoin Testnet",
            NetworkType.LTC => "Litecoin",
            _ => throw new ArgumentException($"Unsupported network: {network}")
        };
    }

    /// <summary>
    /// Attempts to parse string to NetworkType enum (domain validation)
    /// </summary>
    public static bool TryParse(string value, out NetworkType network)
    {
        network = value.ToUpperInvariant() switch
        {
            "ETH" => NetworkType.ETH,
            "DASH" => NetworkType.DASH,
            "BTC" or "BTC_MAIN" or "BTCMAIN" => NetworkType.BTC_MAIN,
            "BTC_TEST3" or "BTCTEST3" => NetworkType.BTC_TEST3,
            "LTC" => NetworkType.LTC,
            _ => default
        };
        return network != default;
    }

    /// <summary>
    /// Parses string (from API route) to NetworkType enum
    /// </summary>
    public static NetworkType Parse(string value)
    {
        if (!TryParse(value, out var network))
            throw new ArgumentException($"Invalid network: {value}");
        return network;
    }
}