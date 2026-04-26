using Demo.Api.Models;

namespace Demo.Api.Contracts;

public sealed class GenerateSignalResponse
{
    public string SignalId { get; set; } = null!;
    public DateTime CreatedAtUtc { get; set; }
    public int SampleCount { get; set; }
    public IReadOnlyList<SignalPoint> Samples { get; set; } = Array.Empty<SignalPoint>();
}
