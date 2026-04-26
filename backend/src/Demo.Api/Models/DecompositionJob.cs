using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Demo.Api.Models;

public sealed class DecompositionJob
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public string Id { get; set; } = null!;

    public string SignalId { get; set; } = null!;

    public DecompositionStatus Status { get; set; }

    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime CreatedAtUtc { get; set; }

    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime? StartedAtUtc { get; set; }

    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime? CompletedAtUtc { get; set; }

    public string? Error { get; set; }

    public IReadOnlyList<ReconstructedSineComponent> Components { get; set; } = Array.Empty<ReconstructedSineComponent>();
}
