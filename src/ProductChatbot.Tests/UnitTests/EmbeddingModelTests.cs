using FluentAssertions;
using ProductChatbot.Infrastructure.Embedding;
using Xunit;

namespace ProductChatbot.Tests.UnitTests;

public class EmbeddingModelTests
{
    private readonly SimpleEmbeddingModel _model = new(384);

    [Fact]
    public void Generate_produces_vector_of_configured_dimension()
    {
        var v = _model.GetEmbedding("black running shoes");
        v.Should().HaveCount(384);
    }

    [Fact]
    public void Generate_produces_unit_normalized_vector()
    {
        var v = _model.GetEmbedding("comfortable leather backpack");
        var magnitude = Math.Sqrt(v.Sum(x => (double)x * x));
        magnitude.Should().BeApproximately(1.0, 1e-3);
    }

    [Fact]
    public void Identical_text_has_similarity_of_one()
    {
        var a = _model.GetEmbedding("wireless noise canceling headphones");
        var b = _model.GetEmbedding("wireless noise canceling headphones");
        _model.CosineSimilarity(a, b).Should().BeApproximately(1.0, 1e-6);
    }

    [Fact]
    public void Related_text_scores_higher_than_unrelated_text()
    {
        var query = _model.GetEmbedding("running shoes for jogging");
        var related = _model.GetEmbedding("lightweight running shoes for daily training");
        var unrelated = _model.GetEmbedding("wireless earbuds with noise cancellation");

        var relatedScore = _model.CosineSimilarity(query, related);
        var unrelatedScore = _model.CosineSimilarity(query, unrelated);

        relatedScore.Should().BeGreaterThan(unrelatedScore);
    }

    [Fact]
    public void Empty_text_returns_zero_vector()
    {
        var v = _model.GetEmbedding("");
        v.Should().OnlyContain(x => x == 0f);
    }
}
