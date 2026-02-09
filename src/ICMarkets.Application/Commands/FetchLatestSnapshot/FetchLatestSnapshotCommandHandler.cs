using AutoMapper;
using ICMarkets.Application.DTOs;
using ICMarkets.Application.Interfaces;
using ICMarkets.Domain.Entities;
using ICMarkets.Domain.Interfaces;
using ICMarkets.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace ICMarkets.Application.Commands.FetchLatestSnapshot;

public class FetchLatestSnapshotCommandHandler(
    IBlockCypherService blockCypherService,
    IBlockchainSnapshotRepository repository,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    ILogger<FetchLatestSnapshotCommandHandler> logger) : IRequestHandler<FetchLatestSnapshotCommand, BlockchainSnapshotDto>
{
    private readonly IBlockCypherService _blockCypherService = blockCypherService;
    private readonly IBlockchainSnapshotRepository _repository = repository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IMapper _mapper = mapper;
    private readonly ILogger<FetchLatestSnapshotCommandHandler> _logger = logger;

    public async Task<BlockchainSnapshotDto> Handle(FetchLatestSnapshotCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching latest snapshot for network {Network}", request.Network);

        var response = await _blockCypherService.FetchNetworkDataAsync(request.Network, cancellationToken);

        var snapshot = BlockchainSnapshot.Create(
            network: request.Network,
            height: response.Height,
            hash: response.Hash,
            time: response.Time,
            health: new NetworkHealth(response.PeerCount, response.UnconfirmedCount),
            rawJson: JsonSerializer.Serialize(response),
            receivedTime: response.ReceivedTime,
            previousHash: response.PreviousHash ?? string.Empty,
            previousUrl: response.PreviousUrl ?? string.Empty,
            latestUrl: response.LatestUrl ?? string.Empty,
            fees: response.HighFeePerKb.HasValue 
                ? new FeeData(response.HighFeePerKb, response.MediumFeePerKb, response.LowFeePerKb)
                : null,
            gas: response.HighGasPrice.HasValue
                ? new GasPrice(response.HighGasPrice, response.MediumGasPrice, response.LowGasPrice)
                : null,
            lastFork: response.LastForkHeight.HasValue && !string.IsNullOrEmpty(response.LastForkHash)
                ? new ForkInfo(response.LastForkHeight.Value, response.LastForkHash)
                : null
        );

        await _repository.AddAsync(snapshot, cancellationToken);
        await _unitOfWork.CommitAsync(cancellationToken);

        _logger.LogInformation(
            "Stored snapshot {Id} for {Network} at height {Height}",
            snapshot.Id, request.Network, snapshot.Height);

        return _mapper.Map<BlockchainSnapshotDto>(snapshot);
    }
}