namespace ProductChatbot.Domain.ValueObjects;

/// <summary>
/// Immutable wrapper around a float[] embedding with vector math helpers.
/// </summary>
public sealed class EmbeddingVector
{
    public IReadOnlyList<float> Values { get; }
    public int Dimension => Values.Count;

    public EmbeddingVector(float[] values)
    {
        Values = values ?? throw new ArgumentNullException(nameof(values));
    }

    public float[] ToArray() => Values.ToArray();

    public double Magnitude()
    {
        double sum = 0;
        for (var i = 0; i < Values.Count; i++)
            sum += (double)Values[i] * Values[i];
        return Math.Sqrt(sum);
    }

    public double CosineSimilarity(EmbeddingVector other)
        => CosineSimilarity(Values, other.Values);

    public static double CosineSimilarity(IReadOnlyList<float> a, IReadOnlyList<float> b)
    {
        if (a.Count == 0 || b.Count == 0 || a.Count != b.Count)
            return 0d;

        double dot = 0, normA = 0, normB = 0;
        for (var i = 0; i < a.Count; i++)
        {
            dot += (double)a[i] * b[i];
            normA += (double)a[i] * a[i];
            normB += (double)b[i] * b[i];
        }

        if (normA == 0 || normB == 0) return 0d;
        return dot / (Math.Sqrt(normA) * Math.Sqrt(normB));
    }
}
