namespace ICMarkets.Domain.Interfaces;

public interface IUnitOfWork
{
    /// <summary>
    /// Saves all pending changes to the database
    /// </summary>
    Task<int> CommitAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Discards all pending changes
    /// </summary>
    Task RollbackAsync(CancellationToken cancellationToken = default);
}