using ICMarkets.Application.DTOs;
using MediatR;

namespace ICMarkets.Application.Queries.GetSnapshotById;

public record GetSnapshotByIdQuery(Guid Id) : IRequest<BlockchainSnapshotDto>;