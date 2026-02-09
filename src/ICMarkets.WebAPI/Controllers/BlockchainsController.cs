using ICMarkets.Application.Commands.FetchLatestSnapshot;
using ICMarkets.Application.DTOs;
using ICMarkets.Application.Queries.GetSnapshotById;
using ICMarkets.Application.Queries.GetSnapshotHistory;
using ICMarkets.Domain.Extensions;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ICMarkets.WebAPI.Controllers;

[ApiController]
[Route("api/blockchains")]
[Produces("application/json")]
public class BlockchainsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<BlockchainsController> _logger;

    public BlockchainsController(IMediator mediator, ILogger<BlockchainsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Fetches latest blockchain data from BlockCypher and stores it
    /// </summary>
    /// <param name="network">Network identifier (eth, dash, btc, btc_test3, ltc)</param>
    /// <param name="cancellationToken"></param>
    /// <returns>The newly created blockchain snapshot</returns>
    /// <response code="201">Returns the newly created snapshot</response>
    /// <response code="400">If the network is invalid</response>
    /// <response code="500">If there was an error fetching from BlockCypher</response>
    [HttpPost("{network}/snapshots")]
    [ProducesResponseType(typeof(BlockchainSnapshotDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FetchAndStore(
        [FromRoute] string network,
        CancellationToken cancellationToken)
    {
        if (!NetworkTypeExtensions.TryParse(network, out var networkType))
        {
            return BadRequest(new { error = $"Invalid network: {network}" });
        }

        var command = new FetchLatestSnapshotCommand(networkType);
        var result = await _mediator.Send(command, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result);
    }

    /// <summary>
    /// Gets the latest blockchain snapshot from the database
    /// </summary>
    /// <param name="network">Network identifier (eth, dash, btc, btc_test3, ltc)</param>
    /// <param name="cancellationToken"></param>
    /// <returns>The most recent snapshot for the network</returns>
    /// <response code="200">Returns the latest snapshot</response>
    /// <response code="404">If no snapshot exists for the network</response>
    /// <response code="400">If the network is invalid</response>
    [HttpGet("{network}/snapshots/latest")]
    [ProducesResponseType(typeof(BlockchainSnapshotDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetLatest(
        [FromRoute] string network,
        CancellationToken cancellationToken)
    {
        if (!NetworkTypeExtensions.TryParse(network, out var networkType))
        {
            return BadRequest(new { error = $"Invalid network: {network}" });
        }

        var query = new GetSnapshotHistoryQuery(networkType, Skip: 0, Take: 1);
        var result = await _mediator.Send(query, cancellationToken);

        if (result.Items.Count == 0)
        {
            return NotFound(new { error = $"No snapshots found for network: {network}" });
        }

        return Ok(result.Items[0]);
    }

    /// <summary>
    /// Gets the paginated history of blockchain snapshots for a specific network
    /// </summary>
    /// <param name="network">Network identifier (eth, dash, btc, btc_test3, ltc)</param>
    /// <param name="skip">Number of records to skip (default: 0)</param>
    /// <param name="take">Number of records to take (default: 20, max: 100)</param>
    /// <param name="cancellationToken"></param>
    /// <returns>Paged list of snapshots ordered by CreatedAt descending</returns>
    /// <response code="200">Returns the paged history</response>
    /// <response code="400">If the network is invalid or pagination parameters are out of range</response>
    [HttpGet("{network}/snapshots")]
    [ProducesResponseType(typeof(PagedResultDto<BlockchainSnapshotDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetHistory(
        [FromRoute] string network,
        [FromQuery] int skip = 0,
        [FromQuery] int take = 20,
        CancellationToken cancellationToken = default)
    {
        if (!NetworkTypeExtensions.TryParse(network, out var networkType))
        {
            return BadRequest(new { error = $"Invalid network: {network}" });
        }

        var query = new GetSnapshotHistoryQuery(networkType, skip, take);
        var result = await _mediator.Send(query, cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Gets a specific blockchain snapshot by ID
    /// </summary>
    /// <param name="id">Snapshot ID</param>
    /// <param name="cancellationToken"></param>
    /// <returns>The blockchain snapshot</returns>
    /// <response code="200">Returns the snapshot</response>
    /// <response code="404">If the snapshot was not found</response>
    [HttpGet("snapshots/{id:guid}")]
    [ProducesResponseType(typeof(BlockchainSnapshotDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var query = new GetSnapshotByIdQuery(id);
        var result = await _mediator.Send(query, cancellationToken);

        return Ok(result);
    }
}  
