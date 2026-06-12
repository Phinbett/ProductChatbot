using ProductChatbot.Domain.Interfaces;

namespace ProductChatbot.Infrastructure.Embedding;

/// <summary>
/// IEmbeddingGenerator adapter over <see cref="SimpleEmbeddingModel"/>.
/// </summary>
public class EmbeddingGenerator : IEmbeddingGenerator
{
    private readonly SimpleEmbeddingModel _model;

    public EmbeddingGenerator(SimpleEmbeddingModel model)
    {
        _model = model;
    }

    public int Dimension => _model.Dimension;

    public float[] Generate(string text) => _model.GetEmbedding(text);

    public double CosineSimilarity(float[] a, float[] b) => _model.CosineSimilarity(a, b);
}
