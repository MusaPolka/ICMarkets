using ICMarkets.Domain.Entities;
using ICMarkets.Domain.Enums;
using ICMarkets.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ICMarkets.Infrastructure.Persistence.Repositories;

public class BlockchainSnapshotRepository(ApplicationDbContext context) : IBlockchainSnapshotRepository
{
    private readonly ApplicationDbContext _context = context;

    public async Task<BlockchainSnapshot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.BlockchainSnapshots
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<BlockchainSnapshot>> GetHistoryAsync(
        NetworkType network,
        int skip,
        int take,
        CancellationToken cancellationToken = default)
    {
        return await _context.BlockchainSnapshots
            .Where(x => x.Network == network)
            .OrderByDescending(x => x.CreatedAt)
            .Skip(skip)
            .Take(take)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetCountAsync(NetworkType network, CancellationToken cancellationToken = default)
    {
        return await _context.BlockchainSnapshots
            .CountAsync(x => x.Network == network, cancellationToken);
    }

    public async Task AddAsync(BlockchainSnapshot snapshot, CancellationToken cancellationToken = default)
    {
        await _context.BlockchainSnapshots.AddAsync(snapshot, cancellationToken);
    }

    public async Task<BlockchainSnapshot?> GetLatestAsync(NetworkType network, CancellationToken cancellationToken = default)
    {
        return await _context.BlockchainSnapshots
            .Where(x => x.Network == network)
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }
}