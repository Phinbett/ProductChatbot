using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ProductChatbot.Application.DTOs;
using ProductChatbot.Domain.Entities;
using ProductChatbot.Domain.Interfaces;

namespace ProductChatbot.Application.Services;

public interface IProductSearchService
{
    Task<IReadOnlyList<SearchResultDto>> SearchAsync(string query, int? limit = null, CancellationToken ct = default);
}

public class ProductSearchService : IProductSearchService
{
    private readonly IRepository<Product> _products;
    private readonly IEmbeddingGenerator _embeddings;
    private readonly IMapper _mapper;
    private readonly ILogger<ProductSearchService> _logger;

    private readonly int _defaultLimit;
    private readonly double _minSimilarity;
    private readonly bool _useHybrid;
    private readonly double _vectorWeight;
    private readonly double _keywordWeight;

    public ProductSearchService(
        IRepository<Product> products,
        IEmbeddingGenerator embeddings,
        IMapper mapper,
        IConfiguration configuration,
        ILogger<ProductSearchService> logger)
    {
        _products = products;
        _embeddings = embeddings;
        _mapper = mapper;
        _logger = logger;

        _defaultLimit = ParseInt(configuration["SearchConfig:DefaultLimit"], 10);
        _minSimilarity = ParseDouble(configuration["SearchConfig:MinSimilarityScore"], 0.1);
        _useHybrid = !bool.TryParse(configuration["SearchConfig:UseHybridSearch"], out var h) || h;
        _vectorWeight = ParseDouble(configuration["SearchConfig:HybridWeight:VectorWeight"], 0.7);
        _keywordWeight = ParseDouble(configuration["SearchConfig:HybridWeight:KeywordWeight"], 0.3);
    }

    public async Task<IReadOnlyList<SearchResultDto>> SearchAsync(string query, int? limit = null, CancellationToken ct = default)
    {
        var take = limit ?? _defaultLimit;
        var products = await _products.ListAllAsync(ct);
        var queryEmbedding = _embeddings.Generate(query);
        var queryTokens = Tokenize(query);

        var scored = new List<SearchResultDto>(products.Count);
        foreach (var product in products)
        {
            var vectorScore = product.Embedding is { Length: > 0 }
                ? Math.Max(0, _embeddings.CosineSimilarity(queryEmbedding, product.Embedding))
                : 0d;

            var keywordScore = KeywordScore(queryTokens, product);

            var hybrid = _useHybrid
                ? (_vectorWeight * vectorScore) + (_keywordWeight * keywordScore)
                : vectorScore;

            var dto = _mapper.Map<ProductDto>(product);
            dto.Similarity = Math.Round(hybrid, 4);
            dto.ScorePercentage = Math.Round(hybrid * 100, 2);

            scored.Add(new SearchResultDto
            {
                Product = dto,
                Similarity = hybrid,
                VectorScore = vectorScore,
                KeywordScore = keywordScore
            });
        }

        var results = scored
            .Where(r => r.Similarity >= _minSimilarity)
            .OrderByDescending(r => r.Similarity)
            .Take(take)
            .ToList();

        _logger.LogDebug("Search '{Query}' -> {Count} results (hybrid={Hybrid}, min={Min}).",
            query, results.Count, _useHybrid, _minSimilarity);

        return results;
    }

    private static double KeywordScore(IReadOnlyCollection<string> queryTokens, Product product)
    {
        if (queryTokens.Count == 0) return 0d;
        var text = product.ToEmbeddingText().ToLowerInvariant();
        var hits = queryTokens.Count(t => text.Contains(t, StringComparison.OrdinalIgnoreCase));
        return (double)hits / queryTokens.Count;
    }

    private static List<string> Tokenize(string text)
        => text.ToLowerInvariant()
            .Split(new[] { ' ', ',', '.', '!', '?', ';', ':', '\n', '\r', '\t', '-', '/' },
                StringSplitOptions.RemoveEmptyEntries)
            .Where(t => t.Length > 1)
            .ToList();

    private static int ParseInt(string? s, int fallback) => int.TryParse(s, out var v) ? v : fallback;

    private static double ParseDouble(string? s, double fallback)
        => double.TryParse(s, System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out var v) ? v : fallback;
}
