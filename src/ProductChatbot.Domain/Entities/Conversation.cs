namespace ProductChatbot.Domain.Entities;

public class Conversation
{
    public Guid Id { get; set; }
    public string UserIdentifier { get; set; } = string.Empty;
    public string Channel { get; set; } = "web";
    public string? DetectedLanguage { get; set; }
    public string Status { get; set; } = "active";
    public DateTime StartedAt { get; set; }
    public DateTime LastActiveAt { get; set; }

    // Navigation
    public ICollection<Message> Messages { get; set; } = new List<Message>();
}
