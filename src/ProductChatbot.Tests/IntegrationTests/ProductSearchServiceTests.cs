using System.Linq.Expressions;
using AutoMapper;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using ProductChatbot.Application.Mappings;
using ProductChatbot.Application.Services;
using ProductChatbot.Domain.Entities;
using ProductChatbot.Domain.Interfaces;
using ProductChatbot.Infrastructure.Embedding;
using Xunit;

namespace ProductChatbot.Tests.IntegrationTests;

public class ProductSearchServiceTests
{
    private static ProductSearchService CreateService(IReadOnlyList<Product> products)
    {
        var embeddings = new EmbeddingGenerator(new SimpleEmbeddingModel(384));
        var mapper = new MapperConfiguration(c => c.AddProfile<MappingProfile>()).CreateMapper();
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["SearchConfig:DefaultLimit"] = "5",
            ["SearchConfig:MinSimilarityScore"] = "0.05",
            ["SearchConfig:UseHybridSearch"] = "true",
            ["SearchConfig:HybridWeight:VectorWeight"] = "0.7",
            ["SearchConfig:HybridWeight:KeywordWeight"] = "0.3",
        }).Build();

        return new ProductSearchService(
            new FakeProductRepository(products), embeddings, mapper, config, NullLogger<ProductSearchService>.Instance);
    }

    private static IReadOnlyList<Product> BuildProducts()
    {
        var embeddings = new SimpleEmbeddingModel(384);
        var products = new[]
        {
            Make("Nike Air Max 90", "Running Shoes", "Nike", "Black", "Classic running shoes with air cushioning"),
            Make("Sony WH-1000XM5", "Electronics", "Sony", "Black", "Noise canceling wireless headphones"),
            Make("Leather Backpack", "Accessories", "Urban", "Brown", "Genuine leather backpack for laptop"),
        };
        foreach (var p in products)
            p.Embedding = embeddings.GetEmbedding(p.ToEmbeddingText());
        return products;
    }

    private static Product Make(string name, string category, string brand, string color, string desc) => new()
    {
        Id = Guid.NewGuid(),
        Name = name,
        Category = category,
        Brand = brand,
        Color = color,
        Material = "n/a",
        Description = desc,
        Price = 100m,
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow
    };

    [Fact]
    public async Task Search_returns_relevant_product_first()
    {
        var service = CreateService(BuildProducts());

        var results = await service.SearchAsync("wireless headphones with noise cancellation");

        results.Should().NotBeEmpty();
        results[0].Product.Name.Should().Be("Sony WH-1000XM5");
        results[0].Product.ScorePercentage.Should().NotBeNull();
    }

    [Fact]
    public async Task Search_for_running_shoes_ranks_nike_first()
    {
        var service = CreateService(BuildProducts());

        var results = await service.SearchAsync("black running shoes");

        results.Should().NotBeEmpty();
        results[0].Product.Name.Should().Be("Nike Air Max 90");
    }
}

/// <summary>In-memory IRepository for testing without a database provider.</summary>
internal sealed class FakeProductRepository : IRepository<Product>
{
    private readonly List<Product> _items;
    public FakeProductRepository(IEnumerable<Product> items) => _items = items.ToList();

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => Task.FromResult(_items.FirstOrDefault(p => p.Id == id));

    public Task<IReadOnlyList<Product>> ListAllAsync(CancellationToken ct = default)
        => Task.FromResult<IReadOnlyList<Product>>(_items.ToList());

    public Task<IReadOnlyList<Product>> ListAsync(Expression<Func<Product, bool>> predicate, CancellationToken ct = default)
        => Task.FromResult<IReadOnlyList<Product>>(_items.AsQueryable().Where(predicate).ToList());

    public Task<Product> AddAsync(Product entity, CancellationToken ct = default)
    {
        _items.Add(entity);
        return Task.FromResult(entity);
    }

    public Task AddRangeAsync(IEnumerable<Product> entities, CancellationToken ct = default)
    {
        _items.AddRange(entities);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Product entity, CancellationToken ct = default) => Task.CompletedTask;
    public Task DeleteAsync(Product entity, CancellationToken ct = default) => Task.CompletedTask;
    public Task<int> CountAsync(CancellationToken ct = default) => Task.FromResult(_items.Count);
}
