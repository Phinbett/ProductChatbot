namespace ProductChatbot.Domain.Interfaces;

public interface IEmbeddingGenerator
{
    int Dimension { get; }

    /// <summary>Generate a normalized embedding for the supplied text.</summary>
    float[] Generate(string text);

    /// <summary>Cosine similarity between two embeddings (range -1..1).</summary>
    double CosineSimilarity(float[] a, float[] b);
}
