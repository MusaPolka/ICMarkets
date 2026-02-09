using AutoMapper;
using ICMarkets.Application.DTOs;
using ICMarkets.Domain.Exceptions;
using ICMarkets.Domain.Interfaces;
using MediatR;

namespace ICMarkets.Application.Queries.GetSnapshotById;

public class GetSnapshotByIdQueryHandler : IRequestHandler<GetSnapshotByIdQuery, BlockchainSnapshotDto>
{
    private readonly IBlockchainSnapshotRepository _repository;
    private readonly IMapper _mapper;

    public GetSnapshotByIdQueryHandler(
        IBlockchainSnapshotRepository repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<BlockchainSnapshotDto> Handle(GetSnapshotByIdQuery request, CancellationToken cancellationToken)
    {
        var snapshot = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (snapshot is null)
            throw new BlockchainSnapshotNotFoundException(request.Id);

        return _mapper.Map<BlockchainSnapshotDto>(snapshot);
    }
}