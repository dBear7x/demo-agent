using Demo.Api.Models;

namespace Demo.Api.Contracts;

public sealed class GetDecompositionResponse
{
    public string JobId { get; set; } = null!;
    public string SignalId { get; set; } = null!;
    public DecompositionStatus Status { get; set; }
    public DateTime? StartedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public string? Error { get; set; }
    public IReadOnlyList<ReconstructedSineComponent> Components { get; set; } = Array.Empty<ReconstructedSineComponent>();
}
