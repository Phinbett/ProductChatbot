namespace ProductChatbot.Application.DTOs;

public class FeedbackDto
{
    public Guid? MessageId { get; set; }
    public Guid? ProductId { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public string? Query { get; set; }
    public bool WasHelpful { get; set; }
}

public class SearchResultDto
{
    public ProductDto Product { get; set; } = new();
    public double Similarity { get; set; }
    public double VectorScore { get; set; }
    public double KeywordScore { get; set; }
}
