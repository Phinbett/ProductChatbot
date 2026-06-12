namespace ProductChatbot.Domain.Entities;

public class TrainingData
{
    public Guid Id { get; set; }

    /// <summary>Example user query.</summary>
    public string Query { get; set; } = string.Empty;

    /// <summary>Expected / ideal assistant response or intent label.</summary>
    public string ExpectedResponse { get; set; } = string.Empty;

    /// <summary>Intent category, e.g. "product_search", "greeting", "price_inquiry".</summary>
    public string Intent { get; set; } = string.Empty;

    public string Language { get; set; } = "en";

    /// <summary>Optional embedding of the training query.</summary>
    public float[]? Embedding { get; set; }

    public DateTime CreatedAt { get; set; }
}
