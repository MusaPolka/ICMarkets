using ICMarkets.Domain.Entities;
using ICMarkets.Domain.Enums;

namespace ICMarkets.Domain.Interfaces;

public interface IBlockchainSnapshotRepository
{
    /// <summary>
    /// Gets a blockchain snapshot by ID
    /// </summary>
    Task<BlockchainSnapshot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Gets paginated history of snapshots for a specific network, ordered by CreatedAt descending
    /// </summary>
    Task<IReadOnlyList<BlockchainSnapshot>> GetHistoryAsync(
        NetworkType network, 
        int skip, 
        int take, 
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Gets total count of snapshots for a specific network
    /// </summary>
    Task<int> GetCountAsync(NetworkType network, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Adds a new blockchain snapshot
    /// </summary>
    Task AddAsync(BlockchainSnapshot snapshot, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Gets the most recent snapshot for a specific network
    /// </summary>
    Task<BlockchainSnapshot?> GetLatestAsync(NetworkType network, CancellationToken cancellationToken = default);
}