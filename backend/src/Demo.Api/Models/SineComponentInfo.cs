namespace Demo.Api.Models;

/// <summary>Metadata for one of the 10 source sine terms used to build a signal (stored for reference).</summary>
public sealed class SineComponentInfo
{
    public int Index { get; set; }
    public double Amplitude { get; set; }
    /// <summary>Angular frequency w in the generator: y = A * sin(w * x + phase).</summary>
    public double AngularFrequency { get; set; }
    public double Phase { get; set; }
}
