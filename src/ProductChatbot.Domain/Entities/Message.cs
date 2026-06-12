namespace ProductChatbot.Domain.Entities;

public class Message
{
    public Guid Id { get; set; }
    public Guid ConversationId { get; set; }
    public string Role { get; set; } = string.Empty; // "user" or "assistant"
    public string Content { get; set; } = string.Empty;
    public string? OriginalLanguage { get; set; }
    public string? TranslatedContent { get; set; }
    public float[]? QueryEmbedding { get; set; }
    public string? ProductsReturned { get; set; } // JSON string
    public Guid? ProductClickedId { get; set; }
    public string? SimilarityScores { get; set; } // JSON string
    public int? ResponseTimeMs { get; set; }
    public int? TokensUsed { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation
    public Conversation Conversation { get; set; } = null!;
    public Product? ProductClicked { get; set; }
}
