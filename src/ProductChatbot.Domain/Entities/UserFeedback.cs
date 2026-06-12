namespace ProductChatbot.Domain.Entities;

public class UserFeedback
{
    public Guid Id { get; set; }
    public Guid? MessageId { get; set; }
    public Guid? ProductId { get; set; }

    /// <summary>1-5 star rating or thumbs (1 = down, 5 = up).</summary>
    public int Rating { get; set; }

    public string? Comment { get; set; }

    /// <summary>Original query that produced the result being rated.</summary>
    public string? Query { get; set; }

    public bool WasHelpful { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation
    public Product? Product { get; set; }
}
