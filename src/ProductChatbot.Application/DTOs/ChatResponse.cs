namespace ProductChatbot.Application.DTOs;

public class ChatResponse
{
    public Guid ConversationId { get; set; }
    public Guid MessageId { get; set; }
    public string Reply { get; set; } = string.Empty;
    public string DetectedLanguage { get; set; } = "en";
    public string? TranslatedQuery { get; set; }
    public string Intent { get; set; } = "product_search";
    public List<ProductDto> Products { get; set; } = new();
    public long ResponseTimeMs { get; set; }
}
