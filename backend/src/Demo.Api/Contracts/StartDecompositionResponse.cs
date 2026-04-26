using Demo.Api.Models;

namespace Demo.Api.Contracts;

public sealed class StartDecompositionResponse
{
    public string JobId { get; set; } = null!;
    public string SignalId { get; set; } = null!;
    public DecompositionStatus Status { get; set; }
    public string? Message { get; set; }
}
