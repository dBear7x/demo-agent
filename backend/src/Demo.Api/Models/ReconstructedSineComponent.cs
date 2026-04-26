namespace Demo.Api.Models;

/// <summary>One of the 10 components estimated by Fourier analysis.</summary>
public sealed class ReconstructedSineComponent
{
    public int Index { get; set; }
    public int DftBin { get; set; }
    public IReadOnlyList<SignalPoint> Samples { get; set; } = Array.Empty<SignalPoint>();
}
