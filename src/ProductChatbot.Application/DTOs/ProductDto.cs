namespace ProductChatbot.Application.DTOs;

public class ProductDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string Material { get; set; } = string.Empty;
    public decimal Price { get; set; }

    /// <summary>Cosine/hybrid similarity to the query (0..1). Null for plain listings.</summary>
    public double? Similarity { get; set; }

    /// <summary>Similarity expressed as a percentage for display.</summary>
    public double? ScorePercentage { get; set; }
}
