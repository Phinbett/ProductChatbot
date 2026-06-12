using Microsoft.Extensions.Logging;
using ProductChatbot.Application.DTOs;
using ProductChatbot.Domain.Entities;
using ProductChatbot.Domain.Interfaces;

namespace ProductChatbot.Application.Services;

public interface ITrainingService
{
    Task<Guid> SubmitFeedbackAsync(FeedbackDto dto, CancellationToken ct = default);
    Task<Guid> AddTrainingExampleAsync(string query, string intent, string? expectedResponse, string language, CancellationToken ct = default);
    Task<object> GetStatsAsync(CancellationToken ct = default);
}

public class TrainingService : ITrainingService
{
    private readonly IRepository<UserFeedback> _feedback;
    private readonly IRepository<TrainingData> _training;
    private readonly IEmbeddingGenerator _embeddings;
    private readonly ILogger<TrainingService> _logger;

    public TrainingService(
        IRepository<UserFeedback> feedback,
        IRepository<TrainingData> training,
        IEmbeddingGenerator embeddings,
        ILogger<TrainingService> logger)
    {
        _feedback = feedback;
        _training = training;
        _embeddings = embeddings;
        _logger = logger;
    }

    public async Task<Guid> SubmitFeedbackAsync(FeedbackDto dto, CancellationToken ct = default)
    {
        var entity = new UserFeedback
        {
            Id = Guid.NewGuid(),
            MessageId = dto.MessageId,
            ProductId = dto.ProductId,
            Rating = dto.Rating,
            Comment = dto.Comment,
            Query = dto.Query,
            WasHelpful = dto.WasHelpful,
            CreatedAt = DateTime.UtcNow
        };

        await _feedback.AddAsync(entity, ct);
        _logger.LogInformation("Stored feedback {Id} (rating={Rating}, helpful={Helpful}).",
            entity.Id, entity.Rating, entity.WasHelpful);
        return entity.Id;
    }

    public async Task<Guid> AddTrainingExampleAsync(string query, string intent, string? expectedResponse, string language, CancellationToken ct = default)
    {
        var entity = new TrainingData
        {
            Id = Guid.NewGuid(),
            Query = query,
            Intent = intent,
            ExpectedResponse = expectedResponse ?? string.Empty,
            Language = string.IsNullOrWhiteSpace(language) ? "en" : language,
            Embedding = _embeddings.Generate(query),
            CreatedAt = DateTime.UtcNow
        };

        await _training.AddAsync(entity, ct);
        _logger.LogInformation("Added training example {Id} (intent={Intent}).", entity.Id, intent);
        return entity.Id;
    }

    public async Task<object> GetStatsAsync(CancellationToken ct = default)
    {
        var feedbackCount = await _feedback.CountAsync(ct);
        var trainingCount = await _training.CountAsync(ct);
        var allFeedback = await _feedback.ListAllAsync(ct);

        return new
        {
            FeedbackCount = feedbackCount,
            TrainingExamples = trainingCount,
            AverageRating = allFeedback.Count > 0 ? Math.Round(allFeedback.Average(f => f.Rating), 2) : 0,
            HelpfulPercentage = allFeedback.Count > 0
                ? Math.Round(100.0 * allFeedback.Count(f => f.WasHelpful) / allFeedback.Count, 1)
                : 0
        };
    }
}
