using System.Globalization;
using System.Text;
using ProductChatbot.Domain.ValueObjects;

namespace ProductChatbot.Infrastructure.Embedding;

/// <summary>
/// Deterministic, dependency-free embedding model based on feature hashing
/// (the "hashing trick") over word unigrams + bigrams + character trigrams.
/// Produces L2-normalized vectors so dot product == cosine similarity.
/// No external API or model download is required.
/// </summary>
public class SimpleEmbeddingModel
{
    public int Dimension { get; }

    public SimpleEmbeddingModel(int dimension = 384)
    {
        if (dimension <= 0) throw new ArgumentOutOfRangeException(nameof(dimension));
        Dimension = dimension;
    }

    public float[] GetEmbedding(string text)
    {
        var vector = new float[Dimension];
        if (string.IsNullOrWhiteSpace(text))
            return vector;

        var tokens = Tokenize(text);

        // Unigrams
        foreach (var token in tokens)
            AddFeature(vector, token, weight: 1.0f);

        // Bigrams (capture short phrases like "running shoes")
        for (var i = 0; i < tokens.Count - 1; i++)
            AddFeature(vector, tokens[i] + "_" + tokens[i + 1], weight: 0.6f);

        // Character trigrams for fuzzy / cross-language robustness
        foreach (var token in tokens)
            foreach (var trigram in CharTrigrams(token))
                AddFeature(vector, "#" + trigram, weight: 0.3f);

        Normalize(vector);
        return vector;
    }

    public double CosineSimilarity(float[] a, float[] b)
        => EmbeddingVector.CosineSimilarity(a, b);

    private void AddFeature(float[] vector, string feature, float weight)
    {
        var hash = Fnv1a(feature);
        var index = (int)(hash % (uint)Dimension);
        // Sign hashing reduces collision bias.
        var sign = ((hash >> 31) & 1) == 0 ? 1f : -1f;
        vector[index] += sign * weight;
    }

    private static List<string> Tokenize(string text)
    {
        var tokens = new List<string>();
        var sb = new StringBuilder();
        foreach (var ch in text.ToLowerInvariant())
        {
            if (char.IsLetterOrDigit(ch))
            {
                sb.Append(ch);
            }
            else if (sb.Length > 0)
            {
                tokens.Add(sb.ToString());
                sb.Clear();
            }
        }
        if (sb.Length > 0) tokens.Add(sb.ToString());
        return tokens;
    }

    private static IEnumerable<string> CharTrigrams(string token)
    {
        if (token.Length < 3) yield break;
        var padded = "^" + token + "$";
        for (var i = 0; i < padded.Length - 2; i++)
            yield return padded.Substring(i, 3);
    }

    private static void Normalize(float[] vector)
    {
        double norm = 0;
        for (var i = 0; i < vector.Length; i++)
            norm += (double)vector[i] * vector[i];
        norm = Math.Sqrt(norm);
        if (norm <= 1e-9) return;
        for (var i = 0; i < vector.Length; i++)
            vector[i] = (float)(vector[i] / norm);
    }

    private static uint Fnv1a(string text)
    {
        const uint offset = 2166136261;
        const uint prime = 16777619;
        var hash = offset;
        foreach (var ch in text)
        {
            hash ^= ch;
            hash *= prime;
        }
        return hash;
    }
}
