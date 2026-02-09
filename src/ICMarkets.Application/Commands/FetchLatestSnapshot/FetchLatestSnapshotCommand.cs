using ICMarkets.Application.DTOs;
using ICMarkets.Domain.Enums;
using MediatR;

namespace ICMarkets.Application.Commands.FetchLatestSnapshot;

public record FetchLatestSnapshotCommand(NetworkType Network) : IRequest<BlockchainSnapshotDto>;