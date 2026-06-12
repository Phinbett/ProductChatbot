using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductChatbot.Infrastructure.Data;
using ProductChatbot.Infrastructure.Embedding;

namespace ProductChatbot.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DebugController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly SimpleEmbeddingModel _embeddingModel;
    private readonly ILogger<DebugController> _logger;

    public DebugController(AppDbContext context, SimpleEmbeddingModel embeddingModel, ILogger<DebugController> logger)
    {
        _context = context;
        _embeddingModel = embeddingModel;
        _logger = logger;
    }

    [HttpGet("embeddings/{productId:guid}")]
    public async Task<IActionResult> GetProductEmbedding(Guid productId, CancellationToken ct)
    {
        var product = await _context.Products.FindAsync(new object[] { productId }, ct);
        if (product == null) return NotFound();

        var embedding = product.Embedding ?? Array.Empty<float>();
        return Ok(new
        {
            product.Name,
            EmbeddingPreview = embedding.Take(10).ToArray(),
            EmbeddingLength = embedding.Length,
            VectorNorm = Math.Sqrt(embedding.Sum(x => (double)x * x))
        });
    }

    [HttpGet("similarity")]
    public async Task<IActionResult> TestSimilarity([FromQuery] string query, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(query))
            return BadRequest(new { error = "Query parameter 'query' is required." });

        var queryEmbedding = _embeddingModel.GetEmbedding(query);
        var products = await _context.Products.AsNoTracking().ToListAsync(ct);

        var results = products
            .Select(p =>
            {
                var similarity = _embeddingModel.CosineSimilarity(queryEmbedding, p.Embedding ?? Array.Empty<float>());
                return new
                {
                    p.Name,
                    Similarity = Math.Round(similarity, 4),
                    ScorePercentage = Math.Round(similarity * 100, 2)
                };
            })
            .OrderByDescending(r => r.Similarity)
            .Take(5);

        return Ok(results);
    }

    [HttpGet("vector-stats")]
    public async Task<IActionResult> GetVectorStatistics(CancellationToken ct)
    {
        var products = await _context.Products.AsNoTracking().ToListAsync(ct);
        var withEmbeddings = products.Where(p => p.Embedding is { Length: > 0 }).ToList();

        return Ok(new
        {
            TotalProducts = products.Count,
            ProductsWithEmbeddings = withEmbeddings.Count,
            EmbeddingDimension = _embeddingModel.Dimension,
            AverageVectorMagnitude = withEmbeddings.Count > 0
                ? withEmbeddings.Average(p => Math.Sqrt(p.Embedding!.Sum(x => (double)x * x)))
                : 0,
            SampleEmbedding = withEmbeddings.FirstOrDefault()?.Embedding!.Take(5).ToArray()
        });
    }
}
