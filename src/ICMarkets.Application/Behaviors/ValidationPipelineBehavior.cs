using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ICMarkets.Application.Behaviors;

/// <summary>
/// Pipeline behavior that validates requests using FluentValidation
/// Executes before the request handler
/// </summary>
public class ValidationPipelineBehavior<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> validators,
    ILogger<ValidationPipelineBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators = validators;
    private readonly ILogger<ValidationPipelineBehavior<TRequest, TResponse>> _logger = logger;

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!_validators.Any())
        {
            return await next();
        }

        var requestName = typeof(TRequest).Name;
        _logger.LogInformation("Validating request {RequestName}", requestName);

        var context = new ValidationContext<TRequest>(request);

        var validationResults = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        var failures = validationResults
            .SelectMany(result => result.Errors)
            .Where(failure => failure != null)
            .ToList();

        if (failures.Count != 0)
        {
            _logger.LogWarning(
                "Validation failed for {RequestName}. Errors: {ErrorCount}",
                requestName,
                failures.Count);

            throw new ValidationException(failures);
        }

        _logger.LogInformation("Validation successful for {RequestName}", requestName);

        return await next();
    }
}