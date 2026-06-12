using System.Diagnostics;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using ProductChatbot.Application.DTOs;
using ProductChatbot.Domain.Entities;
using ProductChatbot.Domain.Interfaces;

namespace ProductChatbot.Application.Services;

public interface IChatService
{
    Task<ChatResponse> ProcessAsync(ChatRequest request, CancellationToken ct = default);
}

public class ChatService : IChatService
{
    private readonly IProductSearchService _search;
    private readonly ILanguageDetector _languageDetector;
    private readonly ITranslationService _translation;
    private readonly IEmbeddingGenerator _embeddings;
    private readonly IRepository<Conversation> _conversations;
    private readonly IRepository<Message> _messages;
    private readonly ILogger<ChatService> _logger;

    public ChatService(
        IProductSearchService search,
        ILanguageDetector languageDetector,
        ITranslationService translation,
        IEmbeddingGenerator embeddings,
        IRepository<Conversation> conversations,
        IRepository<Message> messages,
        ILogger<ChatService> logger)
    {
        _search = search;
        _languageDetector = languageDetector;
        _translation = translation;
        _embeddings = embeddings;
        _conversations = conversations;
        _messages = messages;
        _logger = logger;
    }

    public async Task<ChatResponse> ProcessAsync(ChatRequest request, CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();

        var language = string.IsNullOrWhiteSpace(request.Language)
            ? _languageDetector.Detect(request.Message)
            : request.Language!.ToLowerInvariant();

        var englishQuery = language == "en"
            ? request.Message
            : _translation.TranslateToEnglish(request.Message, language);

        var intent = DetectIntent(englishQuery);

        var products = new List<ProductDto>();
        IReadOnlyList<SearchResultDto> searchResults = Array.Empty<SearchResultDto>();

        if (intent is "product_search" or "price_inquiry")
        {
            searchResults = await _search.SearchAsync(englishQuery, request.Limit, ct);
            products = searchResults.Select(r => r.Product).ToList();
        }

        var englishReply = BuildReply(intent, englishQuery, products);
        var reply = language == "en" ? englishReply : _translation.TranslateFromEnglish(englishReply, language);

        var conversation = await GetOrCreateConversationAsync(request, language, ct);

        var userMessage = new Message
        {
            Id = Guid.NewGuid(),
            ConversationId = conversation.Id,
            Role = "user",
            Content = request.Message,
            OriginalLanguage = language,
            TranslatedContent = language == "en" ? null : englishQuery,
            QueryEmbedding = _embeddings.Generate(englishQuery),
            CreatedAt = DateTime.UtcNow
        };

        var assistantMessage = new Message
        {
            Id = Guid.NewGuid(),
            ConversationId = conversation.Id,
            Role = "assistant",
            Content = reply,
            OriginalLanguage = language,
            ProductsReturned = products.Count > 0
                ? JsonSerializer.Serialize(products.Select(p => p.Id))
                : null,
            SimilarityScores = searchResults.Count > 0
                ? JsonSerializer.Serialize(searchResults.ToDictionary(r => r.Product.Id, r => Math.Round(r.Similarity, 4)))
                : null,
            ResponseTimeMs = (int)sw.ElapsedMilliseconds,
            CreatedAt = DateTime.UtcNow
        };

        await _messages.AddRangeAsync(new[] { userMessage, assistantMessage }, ct);

        sw.Stop();

        return new ChatResponse
        {
            ConversationId = conversation.Id,
            MessageId = assistantMessage.Id,
            Reply = reply,
            DetectedLanguage = language,
            TranslatedQuery = language == "en" ? null : englishQuery,
            Intent = intent,
            Products = products,
            ResponseTimeMs = sw.ElapsedMilliseconds
        };
    }

    private async Task<Conversation> GetOrCreateConversationAsync(ChatRequest request, string language, CancellationToken ct)
    {
        if (request.ConversationId.HasValue)
        {
            var existing = await _conversations.GetByIdAsync(request.ConversationId.Value, ct);
            if (existing != null)
            {
                existing.LastActiveAt = DateTime.UtcNow;
                existing.DetectedLanguage = language;
                await _conversations.UpdateAsync(existing, ct);
                return existing;
            }
        }

        var conversation = new Conversation
        {
            Id = Guid.NewGuid(),
            UserIdentifier = string.IsNullOrWhiteSpace(request.UserIdentifier) ? "anonymous" : request.UserIdentifier!,
            Channel = "web",
            DetectedLanguage = language,
            Status = "active",
            StartedAt = DateTime.UtcNow,
            LastActiveAt = DateTime.UtcNow
        };
        await _conversations.AddAsync(conversation, ct);
        return conversation;
    }

    private static string DetectIntent(string englishQuery)
    {
        var q = englishQuery.ToLowerInvariant();
        if (ContainsAny(q, "hello", "hi ", "hey", "good morning", "good evening")) return "greeting";
        if (ContainsAny(q, "thank", "thanks", "appreciate")) return "gratitude";
        if (ContainsAny(q, "how much", "price of", "cost of", "what is the price", "how expensive")) return "price_inquiry";
        return "product_search";
    }

    private static bool ContainsAny(string text, params string[] needles)
        => needles.Any(n => text.Contains(n, StringComparison.OrdinalIgnoreCase));

    private static string BuildReply(string intent, string query, List<ProductDto> products)
    {
        switch (intent)
        {
            case "greeting":
                return "Hello! I'm your shopping assistant. Tell me what you're looking for and I'll find the best matches.";
            case "gratitude":
                return "You're welcome! Let me know if there's anything else I can help you find.";
            case "price_inquiry":
                if (products.Count == 0)
                    return $"I couldn't find a product matching \"{query}\". Could you give me more details?";
                var top = products[0];
                return $"The {top.Name} ({top.Brand}) is priced at ${top.Price:0.00}.";
            default:
                return products.Count == 0
                    ? $"Sorry, I couldn't find products matching \"{query}\". Try different keywords like a category, brand, or color."
                    : $"I found {products.Count} product(s) matching \"{query}\". Here are the best matches sorted by relevance.";
        }
    }
}
