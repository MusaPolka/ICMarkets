namespace ICMarkets.Domain.Exceptions;

/// <summary>
/// Thrown when blockchain data fails validation
/// </summary>
public class BlockchainDataValidationException : DomainException
{
    public BlockchainDataValidationException(string message)
        : base($"Blockchain data validation failed: {message}") { }
    
    public BlockchainDataValidationException(string message, Exception innerException)
        : base($"Blockchain data validation failed: {message}", innerException) { }
}