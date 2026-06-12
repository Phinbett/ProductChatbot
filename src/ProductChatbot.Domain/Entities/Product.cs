namespace ProductChatbot.Domain.Entities;

public class Product
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string Material { get; set; } = string.Empty;
    public decimal Price { get; set; }

    /// <summary>
    /// 384-dimensional embedding vector stored in PostgreSQL via pgvector.
    /// Nullable because seed rows (via HasData) are inserted without embeddings,
    /// which are then generated and persisted at application startup.
    /// </summary>
    public float[]? Embedding { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation properties
    public ICollection<Message> Messages { get; set; } = new List<Message>();
    public ICollection<UserFeedback> Feedbacks { get; set; } = new List<UserFeedback>();

    /// <summary>
    /// Concatenated text used to generate the product embedding.
    /// </summary>
    public string ToEmbeddingText() =>
        $"{Name}. {Brand}. {Category}. {Color}. {Material}. {Description}";
}
