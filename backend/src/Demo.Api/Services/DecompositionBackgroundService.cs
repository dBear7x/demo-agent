using Demo.Api.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace Demo.Api.Services;

public sealed class DecompositionBackgroundService : BackgroundService
{
    private const int MinDelaySeconds = 10;
    private static readonly Random Rng = new();

    private readonly ILogger<DecompositionBackgroundService> _logger;
    private readonly DecompositionQueueService _queue;
    private readonly IServiceScopeFactory _scopeFactory;

    public DecompositionBackgroundService(
        ILogger<DecompositionBackgroundService> logger,
        DecompositionQueueService queue,
        IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        _queue = queue;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Decomposition worker started");
        await foreach (var jobId in _queue.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var sp = scope.ServiceProvider;
                var ctx = sp.GetRequiredService<DemoMongoContext>();
                var fourier = sp.GetRequiredService<FourierDecompositionService>();
                var options = sp.GetRequiredService<IOptions<DecompositionServiceOptions>>().Value;
                var jobs = ctx.DecompositionJobs;
                var signals = ctx.Signals;

                var jobFilter = Builders<DecompositionJob>.Filter.And(
                    Builders<DecompositionJob>.Filter.Eq(j => j.Id, jobId),
                    Builders<DecompositionJob>.Filter.Eq(j => j.Status, DecompositionStatus.Pending));

                var startUpdate = Builders<DecompositionJob>.Update
                    .Set(j => j.Status, DecompositionStatus.Running)
                    .Set(j => j.StartedAtUtc, DateTime.UtcNow);
                var started = await jobs.FindOneAndUpdateAsync(
                    jobFilter,
                    startUpdate,
                    new FindOneAndUpdateOptions<DecompositionJob, DecompositionJob> { IsUpsert = false },
                    cancellationToken: stoppingToken);

                if (started is null)
                {
                    _logger.LogWarning("Skip job {JobId} (not pending)", jobId);
                    continue;
                }

                var extra = TimeSpan.FromMilliseconds(Rng.Next(0, 500));
                var minDelay = options.MinimumComputeDelay ?? TimeSpan.FromSeconds(MinDelaySeconds);
                await Task.Delay(minDelay + extra, stoppingToken);

                var current = await jobs
                    .Find(j => j.Id == jobId)
                    .FirstOrDefaultAsync(cancellationToken: stoppingToken);
                if (current is null)
                {
                    continue;
                }

                var signal = await signals
                    .Find(s => s.Id == current.SignalId)
                    .FirstOrDefaultAsync(cancellationToken: stoppingToken);
                if (signal is null)
                {
                    await MarkFailed(jobs, jobId, "Signal not found in database.");
                    continue;
                }

                IReadOnlyList<ReconstructedSineComponent> components;
                try
                {
                    components = fourier.Decompose(signal.Samples, 10);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Fourier decomposition failed for {SignalId}", current.SignalId);
                    await MarkFailed(jobs, jobId, ex.Message);
                    continue;
                }

                var successUpdate = Builders<DecompositionJob>.Update
                    .Set(j => j.Status, DecompositionStatus.Succeeded)
                    .Set(j => j.CompletedAtUtc, DateTime.UtcNow)
                    .Set(j => j.Error, (string?)null)
                    .Set(j => j.Components, components);
                await jobs.UpdateOneAsync(
                    j => j.Id == jobId,
                    successUpdate,
                    cancellationToken: stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Decomposition job {JobId} failed in worker", jobId);
            }
        }
    }

    private static async Task MarkFailed(IMongoCollection<DecompositionJob> jobs, string jobId, string? error)
    {
        var u = Builders<DecompositionJob>.Update
            .Set(j => j.Status, DecompositionStatus.Failed)
            .Set(j => j.CompletedAtUtc, DateTime.UtcNow)
            .Set(j => j.Error, error);
        await jobs.UpdateOneAsync(j => j.Id == jobId, u);
    }
}

public sealed class DecompositionServiceOptions
{
    public TimeSpan? MinimumComputeDelay { get; set; } = TimeSpan.FromSeconds(10);
}
