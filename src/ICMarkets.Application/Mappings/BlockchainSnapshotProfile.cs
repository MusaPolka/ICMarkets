using AutoMapper;
using ICMarkets.Application.DTOs;
using ICMarkets.Domain.Entities;
using ICMarkets.Domain.Extensions;
using ICMarkets.Domain.ValueObjects;

namespace ICMarkets.Application.Mappings;

public class BlockchainSnapshotProfile : Profile
{
    public BlockchainSnapshotProfile()
    {
        CreateMap<BlockchainSnapshot, BlockchainSnapshotDto>()
            .ForMember(d => d.Network, opt => opt.MapFrom(s => s.Network.ToString()))
            .ForMember(d => d.NetworkName, opt => opt.MapFrom(s => s.Network.ToDisplayName()));

        CreateMap<NetworkHealth, NetworkHealthDto>();
        CreateMap<FeeData, FeeDataDto>();
        CreateMap<GasPrice, GasPriceDto>();
    }
}