using Demo.Api.Contracts;
using Demo.Api.Models;
using Demo.Api.Services;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace Demo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class DecompositionsController : ControllerBase
{
    private readonly DemoMongoContext _ctx;
    private readonly DecompositionQueueService _queue;
    private readonly ILogger<DecompositionsController> _logger;

    public DecompositionsController(
        DemoMongoContext ctx,
        DecompositionQueueService queue,
        ILogger<DecompositionsController> logger)
    {
        _ctx = ctx;
        _queue = queue;
        _logger = logger;
    }

    /// <summary>Starts (or reuses) an async decomposition for the given signal id.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(StartDecompositionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(StartDecompositionResponse), StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StartDecompositionResponse>> Start(
        [FromBody] StartDecompositionRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.SignalId))
        {
            return BadRequest("SignalId is required.");
        }

        var signal = await _ctx.Signals
            .Find(s => s.Id == request.SignalId)
            .FirstOrDefaultAsync(cancellationToken);
        if (signal is null)
        {
            return NotFound("Signal not found.");
        }

        var existing = await _ctx.DecompositionJobs
            .Find(j => j.SignalId == request.SignalId)
            .SortByDescending(j => j.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

        if (existing is { Status: DecompositionStatus.Pending or DecompositionStatus.Running })
        {
            return Ok(new StartDecompositionResponse
            {
                JobId = existing.Id,
                SignalId = existing.SignalId,
                Status = existing.Status,
                Message = "A decomposition is already in progress for this signal."
            });
        }

        var job = new DecompositionJob
        {
            Id = Guid.NewGuid().ToString("N"),
            SignalId = request.SignalId,
            Status = DecompositionStatus.Pending,
            CreatedAtUtc = DateTime.UtcNow
        };
        await _ctx.DecompositionJobs.InsertOneAsync(job, cancellationToken: cancellationToken);
        await _queue.EnqueueAsync(job.Id, cancellationToken);

        _logger.LogInformation("Enqueued decomposition job {JobId} for signal {SignalId}", job.Id, request.SignalId);

        return Accepted(new StartDecompositionResponse
        {
            JobId = job.Id,
            SignalId = job.SignalId,
            Status = job.Status,
            Message = "Decomposition job accepted."
        });
    }

    /// <summary>Gets the latest decomposition for a signal (for polling status and results).</summary>
    [HttpGet("{signalId}")]
    [ProducesResponseType(typeof(GetDecompositionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GetDecompositionResponse>> Get(
        [FromRoute] string signalId,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(signalId))
        {
            return BadRequest("signalId is required.");
        }

        var job = await _ctx.DecompositionJobs
            .Find(j => j.SignalId == signalId)
            .SortByDescending(j => j.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);
        if (job is null)
        {
            return NotFound("No decomposition job for this signal yet.");
        }

        return Ok(new GetDecompositionResponse
        {
            JobId = job.Id,
            SignalId = job.SignalId,
            Status = job.Status,
            StartedAtUtc = job.StartedAtUtc,
            CompletedAtUtc = job.CompletedAtUtc,
            Error = job.Error,
            Components = job.Components
        });
    }
}
