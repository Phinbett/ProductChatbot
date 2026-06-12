using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Pgvector;

namespace ProductChatbot.Infrastructure.Data.Configurations;

/// <summary>
/// Shared converter + comparer to persist a <c>float[]</c> embedding as a
/// pgvector <c>vector</c> column.
/// </summary>
public static class VectorConverters
{
    public const int Dimension = 384;
    public const string ColumnType = "vector(384)";

    public static readonly ValueConverter<float[]?, Vector?> Converter = new(
        v => v == null ? null : new Vector(v),
        v => v == null ? null : v.ToArray());

    public static readonly ValueComparer<float[]?> Comparer = new(
        (a, b) => (a == null && b == null) || (a != null && b != null && a.SequenceEqual(b)),
        v => v == null ? 0 : v.Aggregate(0, (acc, f) => HashCode.Combine(acc, f.GetHashCode())),
        v => v == null ? null : v.ToArray());
}
