using AutoMapper;
using ICMarkets.Application.DTOs;
using ICMarkets.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ICMarkets.Application.Queries.GetSnapshotHistory;

public class GetSnapshotHistoryQueryHandler(
    IBlockchainSnapshotRepository repository,
    IMapper mapper,
    ILogger<GetSnapshotHistoryQueryHandler> logger) : IRequestHandler<GetSnapshotHistoryQuery, PagedResultDto<BlockchainSnapshotDto>>
{
    private readonly IBlockchainSnapshotRepository _repository = repository;
    private readonly IMapper _mapper = mapper;
    private readonly ILogger<GetSnapshotHistoryQueryHandler> _logger = logger;

    public async Task<PagedResultDto<BlockchainSnapshotDto>> Handle(
        GetSnapshotHistoryQuery request, 
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Fetching history for {Network}, skip: {Skip}, take: {Take}",
            request.Network, request.Skip, request.Take);

        var snapshots = await _repository.GetHistoryAsync(
            request.Network, 
            request.Skip, 
            request.Take, 
            cancellationToken);

        var totalCount = await _repository.GetCountAsync(request.Network, cancellationToken);

        var items = _mapper.Map<IReadOnlyList<BlockchainSnapshotDto>>(snapshots);

        var totalPages = (int)Math.Ceiling(totalCount / (double)request.Take);
        var currentPage = (request.Skip / request.Take) + 1;

        var pagination = new PaginationDto
        {
            TotalCount = totalCount,
            PageSize = request.Take,
            CurrentPage = currentPage,
            TotalPages = totalPages,
            HasPrevious = currentPage > 1,
            HasNext = currentPage < totalPages
        };

        return new PagedResultDto<BlockchainSnapshotDto>
        {
            Items = items,
            Pagination = pagination
        };
    }
}