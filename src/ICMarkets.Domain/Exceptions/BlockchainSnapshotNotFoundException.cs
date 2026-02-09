using ICMarkets.Domain.Enums;
using ICMarkets.Domain.Extensions;

namespace ICMarkets.Domain.Exceptions;

/// <summary>
/// Thrown when a blockchain snapshot is not found
/// </summary>
public class BlockchainSnapshotNotFoundException : DomainException
{
    public BlockchainSnapshotNotFoundException(Guid id)
        : base($"Blockchain snapshot with ID '{id}' was not found.") { }
    
    public BlockchainSnapshotNotFoundException(NetworkType network)
        : base($"No blockchain snapshot found for network '{network.ToDisplayName()}'.") { }
}