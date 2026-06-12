using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProductChatbot.Domain.Entities;
using ProductChatbot.Domain.Interfaces;

namespace ProductChatbot.Infrastructure.Data.SeedData;

/// <summary>
/// Runtime seeder that runs after migrations to:
///  1) generate + persist embeddings for products inserted via HasData,
///  2) seed sample conversations / training data / feedback (idempotent).
/// </summary>
public class DatabaseSeeder
{
    private readonly AppDbContext _context;
    private readonly IEmbeddingGenerator _embeddings;
    private readonly ILogger<DatabaseSeeder> _logger;

    public DatabaseSeeder(AppDbContext context, IEmbeddingGenerator embeddings, ILogger<DatabaseSeeder> logger)
    {
        _context = context;
        _embeddings = embeddings;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken ct = default)
    {
        await GenerateProductEmbeddingsAsync(ct);
        await SeedConversationsAsync(ct);
        await SeedTrainingDataAsync(ct);
        await SeedFeedbackAsync(ct);
    }

    private async Task GenerateProductEmbeddingsAsync(CancellationToken ct)
    {
        var pending = await _context.Products
            .Where(p => p.Embedding == null)
            .ToListAsync(ct);

        if (pending.Count == 0)
        {
            _logger.LogInformation("All products already have embeddings.");
            return;
        }

        foreach (var product in pending)
            product.Embedding = _embeddings.Generate(product.ToEmbeddingText());

        await _context.SaveChangesAsync(ct);
        _logger.LogInformation("Generated embeddings for {Count} products (dim={Dim}).",
            pending.Count, _embeddings.Dimension);
    }

    private async Task SeedConversationsAsync(CancellationToken ct)
    {
        if (await _context.Conversations.AnyAsync(ct)) return;

        var conversations = ConversationSeeder.GetConversations();
        foreach (var conversation in conversations)
            foreach (var message in conversation.Messages.Where(m => m.Role == "user"))
                message.QueryEmbedding = _embeddings.Generate(message.TranslatedContent ?? message.Content);

        await _context.Conversations.AddRangeAsync(conversations, ct);
        await _context.SaveChangesAsync(ct);
        _logger.LogInformation("Seeded {Count} sample conversations.", conversations.Count);
    }

    private async Task SeedTrainingDataAsync(CancellationToken ct)
    {
        if (await _context.TrainingData.AnyAsync(ct)) return;

        var training = ConversationSeeder.GetTrainingData();
        foreach (var item in training)
            item.Embedding = _embeddings.Generate(item.Query);

        await _context.TrainingData.AddRangeAsync(training, ct);
        await _context.SaveChangesAsync(ct);
        _logger.LogInformation("Seeded {Count} training examples.", training.Count);
    }

    private async Task SeedFeedbackAsync(CancellationToken ct)
    {
        if (await _context.UserFeedbacks.AnyAsync(ct)) return;

        var feedback = new List<UserFeedback>
        {
            new()
            {
                Id = Guid.Parse("fb000001-0000-0000-0000-000000000001"),
                ProductId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Rating = 5,
                Comment = "Exactly what I was looking for!",
                Query = "black running shoes",
                WasHelpful = true,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new()
            {
                Id = Guid.Parse("fb000002-0000-0000-0000-000000000002"),
                ProductId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                Rating = 4,
                Comment = "Great headphones, a bit pricey.",
                Query = "noise canceling headphones",
                WasHelpful = true,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        };

        await _context.UserFeedbacks.AddRangeAsync(feedback, ct);
        await _context.SaveChangesAsync(ct);
        _logger.LogInformation("Seeded {Count} feedback records.", feedback.Count);
    }
}
