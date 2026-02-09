using ICMarkets.Domain.Enums;

namespace ICMarkets.Infrastructure.Extensions;

public static class NetworkTypeExtensions
{
    /// <summary>
    /// Maps enum to BlockCypher API URL path segment
    /// </summary>
    public static string ToBlockCypherPath(this NetworkType network)
    {
        return network switch
        {
            NetworkType.ETH => "eth/main",
            NetworkType.DASH => "dash/main",
            NetworkType.BTC_MAIN => "btc/main",
            NetworkType.BTC_TEST3 => "btc/test3",
            NetworkType.LTC => "ltc/main",
            _ => throw new ArgumentException($"Unsupported network: {network}")
        };
    }

    /// <summary>
    /// Maps enum to expected "chain" value from BlockCypher response
    /// </summary>
    public static string ToExpectedChain(this NetworkType network)
    {
        return network switch
        {
            NetworkType.ETH => "ETH.main",
            NetworkType.DASH => "DASH.main",
            NetworkType.BTC_MAIN => "BTC.main",
            NetworkType.BTC_TEST3 => "BTC.test3",
            NetworkType.LTC => "LTC.main",
            _ => throw new ArgumentException($"Unsupported network: {network}")
        };
    }
}