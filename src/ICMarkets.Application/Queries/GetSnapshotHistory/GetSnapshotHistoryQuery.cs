using ICMarkets.Application.DTOs;
using ICMarkets.Domain.Enums;
using MediatR;

namespace ICMarkets.Application.Queries.GetSnapshotHistory;

public record GetSnapshotHistoryQuery(
    NetworkType Network,
    int Skip = 0,
    int Take = 20
) : IRequest<PagedResultDto<BlockchainSnapshotDto>>;