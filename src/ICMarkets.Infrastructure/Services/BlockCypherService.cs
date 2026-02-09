using ICMarkets.Application.Interfaces;
using ICMarkets.Domain.Enums;
using ICMarkets.Domain.Exceptions;
using ICMarkets.Infrastructure.Extensions;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;
using System.Text.Json;

namespace ICMarkets.Infrastructure.Services;

public class BlockCypherService(HttpClient httpClient, ILogger<BlockCypherService> logger) : IBlockCypherService
{
    private readonly HttpClient _httpClient = httpClient;
    private readonly ILogger<BlockCypherService> _logger = logger;
    private const string BaseUrl = "https://api.blockcypher.com/v1";

    public async Task<BlockCypherResponse> FetchNetworkDataAsync(
        NetworkType network, 
        CancellationToken cancellationToken = default)
    {
        var path = network.ToBlockCypherPath();
        var url = $"{BaseUrl}/{path}";

        _logger.LogInformation("Fetching blockchain data from {Url}", url);

        try
        {
            var response = await _httpClient.GetFromJsonAsync<BlockCypherApiResponse>(
                url, 
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true },
                cancellationToken) ?? throw new BlockchainDataValidationException("Received null response from BlockCypher API");

            var chainName = response.Name ?? string.Empty;
            var expectedChain = network.ToExpectedChain();

            if (!string.Equals(chainName, expectedChain, StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogWarning(
                    "Chain mismatch for {Network}: expected {Expected}, got {Actual}",
                    network, expectedChain, chainName);

                throw new BlockchainDataValidationException(
                    $"Chain mismatch: expected {expectedChain}, got {chainName}");
            }

            _logger.LogInformation(
                "Successfully fetched {Network} data at height {Height}",
                network, response.Height);

            return new BlockCypherResponse
            {
                Chain = chainName,
                Height = response.Height,
                Hash = response.Hash ?? string.Empty,
                Time = response.Time,
                ReceivedTime = response.ReceivedTime,
                PreviousHash = response.PreviousHash,
                PreviousUrl = response.PreviousUrl,
                LatestUrl = response.LatestUrl,
                PeerCount = response.PeerCount,
                UnconfirmedCount = response.UnconfirmedCount,
                HighFeePerKb = response.HighFeePerKb,
                MediumFeePerKb = response.MediumFeePerKb,
                LowFeePerKb = response.LowFeePerKb,
                HighGasPrice = response.HighGasPrice,
                MediumGasPrice = response.MediumGasPrice,
                LowGasPrice = response.LowGasPrice,
                LastForkHeight = response.LastForkHeight,
                LastForkHash = response.LastForkHash
            };
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error fetching data from BlockCypher for {Network}", network);
            throw new BlockchainDataValidationException(
                $"Failed to fetch data from BlockCypher: {ex.Message}", ex);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "JSON deserialization error for {Network}", network);
            throw new BlockchainDataValidationException(
                $"Failed to deserialize BlockCypher response: {ex.Message}", ex);
        }
    }

    private class BlockCypherApiResponse
    {
        public string? Name { get; set; }
        public long Height { get; set; }
        public string? Hash { get; set; }
        public DateTime Time { get; set; }
        public DateTime? ReceivedTime { get; set; }
        public string? PreviousHash { get; set; }
        public string? PreviousUrl { get; set; }
        public string? LatestUrl { get; set; }
        public int PeerCount { get; set; }
        public int UnconfirmedCount { get; set; }
        public long? HighFeePerKb { get; set; }
        public long? MediumFeePerKb { get; set; }
        public long? LowFeePerKb { get; set; }
        public long? HighGasPrice { get; set; }
        public long? MediumGasPrice { get; set; }
        public long? LowGasPrice { get; set; }
        public long? LastForkHeight { get; set; }
        public string? LastForkHash { get; set; }
    }
}