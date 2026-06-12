namespace ProductChatbot.Application.DTOs;

public class ChatRequest
{
    public string Message { get; set; } = string.Empty;
    public string? UserIdentifier { get; set; }
    public Guid? ConversationId { get; set; }

    /// <summary>Optional language override (ISO-639-1). Auto-detected when omitted.</summary>
    public string? Language { get; set; }

    /// <summary>Maximum number of products to return.</summary>
    public int? Limit { get; set; }
}
