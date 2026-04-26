using System.Numerics;
using Demo.Api.Models;
using MathNet.Numerics.IntegralTransforms;

namespace Demo.Api.Services;

/// <summary>Estimates the dominant sinusoidal terms via spectral masking (IFFT of bin pairs).</summary>
public sealed class FourierDecompositionService
{
    public IReadOnlyList<ReconstructedSineComponent> Decompose(IReadOnlyList<SignalPoint> samples, int topCount = 10)
    {
        if (samples.Count < 4)
        {
            throw new ArgumentException("At least 4 samples are required.", nameof(samples));
        }

        var n = samples.Count;
        var spec = new Complex[n];
        for (var i = 0; i < n; i++)
        {
            spec[i] = new Complex(samples[i].Y, 0);
        }

        Fourier.Forward(spec, FourierOptions.AsymmetricScaling);

        // Magnitude of positive half (exclude DC for ranking; DC will be added only if in top)
        var half = n / 2;
        var binScore = new List<(int k, double mag)>();
        for (var k = 1; k < half; k++)
        {
            binScore.Add((k, spec[k].Magnitude));
        }

        var ordered = binScore
            .OrderByDescending(t => t.mag)
            .ToList();

        var picked = new List<int>();
        foreach (var (k, _) in ordered)
        {
            if (picked.Count >= topCount) break;
            if (!picked.Contains(k))
            {
                picked.Add(k);
            }
        }

        if (picked.Count < topCount)
        {
            // If not enough (unlikely with n large), add more from full range
            for (var k = 1; k < half && picked.Count < topCount; k++)
            {
                if (!picked.Contains(k)) picked.Add(k);
            }
        }

        picked.Sort();
        var x = samples.Select(s => s.X).ToArray();

        var result = new List<ReconstructedSineComponent>(picked.Count);
        for (var i = 0; i < picked.Count; i++)
        {
            var k = picked[i];
            var mask = new Complex[n];
            // Zero all, then copy pair for real signal
            if (k == 0)
            {
                mask[0] = spec[0];
            }
            else
            {
                mask[k] = spec[k];
                var other = n - k;
                if (other < n)
                {
                    mask[other] = spec[other];
                }
            }

            Fourier.Inverse(mask, FourierOptions.AsymmetricScaling);

            var compSamples = new List<SignalPoint>(n);
            for (var j = 0; j < n; j++)
            {
                compSamples.Add(new SignalPoint
                {
                    X = x[j],
                    Y = mask[j].Real
                });
            }

            result.Add(new ReconstructedSineComponent
            {
                Index = i,
                DftBin = k,
                Samples = compSamples
            });
        }

        return result;
    }
}
