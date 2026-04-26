using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Demo.Api.Models;

public sealed class SignalRecord
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public string Id { get; set; } = null!;

    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime CreatedAtUtc { get; set; }

    public IReadOnlyList<SignalPoint> Samples { get; set; } = Array.Empty<SignalPoint>();

    public double Amplitude { get; set; }

    public IReadOnlyList<SineComponentInfo> SourceComponents { get; set; } = Array.Empty<SineComponentInfo>();
}
