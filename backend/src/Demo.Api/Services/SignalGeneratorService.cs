using Demo.Api.Models;
using MongoDB.Driver;

namespace Demo.Api.Services;

public sealed class SignalGeneratorService
{
    public const int DefaultSampleCount = 1024;
    public const double XMin = -2 * Math.PI;
    public const double XMax = 2 * Math.PI;
    private const int ComponentCount = 10;
    private const int MinK = 1;
    private const int MaxK = 48;
    private static readonly Random Random = new();

    private readonly IMongoCollection<SignalRecord> _signals;

    public SignalGeneratorService(DemoMongoContext ctx) => _signals = ctx.Signals;

    public async Task<SignalRecord> GenerateAndSaveAsync(CancellationToken cancellationToken = default)
    {
        var kValues = SampleUniqueK(ComponentCount, MinK, MaxK);
        var phases = Enumerable.Range(0, ComponentCount)
            .Select(_ => Random.NextDouble() * 2 * Math.PI)
            .ToArray();

        const double amplitude = 1.0;
        var n = DefaultSampleCount;
        var samples = new List<SignalPoint>(n);
        var xStep = (XMax - XMin) / (n - 1);

        for (var i = 0; i < n; i++)
        {
            var x = XMin + i * xStep;
            var y = 0.0;
            for (var t = 0; t < ComponentCount; t++)
            {
                var w = (double)kValues[t];
                y += amplitude * Math.Sin(w * x + phases[t]);
            }

            samples.Add(new SignalPoint { X = x, Y = y });
        }

        var source = new SineComponentInfo[ComponentCount];
        for (var t = 0; t < ComponentCount; t++)
        {
            source[t] = new SineComponentInfo
            {
                Index = t,
                Amplitude = amplitude,
                AngularFrequency = kValues[t],
                Phase = phases[t]
            };
        }

        var id = Guid.NewGuid().ToString("N");
        var record = new SignalRecord
        {
            Id = id,
            CreatedAtUtc = DateTime.UtcNow,
            Samples = samples,
            Amplitude = amplitude,
            SourceComponents = source
        };

        await _signals.InsertOneAsync(record, cancellationToken: cancellationToken);
        return record;
    }

    private static int[] SampleUniqueK(int count, int min, int max)
    {
        var set = new HashSet<int>();
        while (set.Count < count)
        {
            set.Add(Random.Next(min, max + 1));
        }

        return set.ToArray();
    }
}
