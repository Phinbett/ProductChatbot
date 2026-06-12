using ProductChatbot.Domain.Entities;

namespace ProductChatbot.Infrastructure.Data.SeedData;

public static class ConversationSeeder
{
    private static readonly DateTime SeedDate = new(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public static List<Conversation> GetConversations()
    {
        return new List<Conversation>
        {
            new()
            {
                Id = Guid.Parse("c0000001-0000-0000-0000-000000000001"),
                UserIdentifier = "demo-user-1",
                Channel = "web",
                DetectedLanguage = "en",
                Status = "active",
                StartedAt = SeedDate,
                LastActiveAt = SeedDate,
                Messages = new List<Message>
                {
                    new()
                    {
                        Id = Guid.Parse("a0000001-0000-0000-0000-000000000001"),
                        Role = "user",
                        Content = "I'm looking for black running shoes under $150",
                        OriginalLanguage = "en",
                        CreatedAt = SeedDate
                    },
                    new()
                    {
                        Id = Guid.Parse("a0000001-0000-0000-0000-000000000002"),
                        Role = "assistant",
                        Content = "Here are some black running shoes under $150 that match your search.",
                        OriginalLanguage = "en",
                        CreatedAt = SeedDate.AddSeconds(1)
                    }
                }
            },
            new()
            {
                Id = Guid.Parse("c0000002-0000-0000-0000-000000000002"),
                UserIdentifier = "demo-user-2",
                Channel = "web",
                DetectedLanguage = "es",
                Status = "active",
                StartedAt = SeedDate,
                LastActiveAt = SeedDate,
                Messages = new List<Message>
                {
                    new()
                    {
                        Id = Guid.Parse("a0000002-0000-0000-0000-000000000001"),
                        Role = "user",
                        Content = "Quiero zapatillas para correr de cuero",
                        OriginalLanguage = "es",
                        TranslatedContent = "i want sneakers for running of leather",
                        CreatedAt = SeedDate
                    },
                    new()
                    {
                        Id = Guid.Parse("a0000002-0000-0000-0000-000000000002"),
                        Role = "assistant",
                        Content = "Encontré estas zapatillas para correr que podrían gustarte.",
                        OriginalLanguage = "es",
                        CreatedAt = SeedDate.AddSeconds(1)
                    }
                }
            }
        };
    }

    public static List<TrainingData> GetTrainingData()
    {
        return new List<TrainingData>
        {
            Train("d0000001", "where are my running shoes", "product_search", "en"),
            Train("d0000002", "I need cheap black sneakers", "product_search", "en"),
            Train("d0000003", "show me wireless headphones", "product_search", "en"),
            Train("d0000004", "how much does the watch cost", "price_inquiry", "en"),
            Train("d0000005", "hello", "greeting", "en"),
            Train("d0000006", "thanks for your help", "gratitude", "en"),
            Train("d0000007", "quiero zapatos rojos baratos", "product_search", "es"),
            Train("d0000008", "hola", "greeting", "es"),
            Train("d0000009", "je cherche des chaussures de course", "product_search", "fr"),
            Train("d0000010", "bonjour", "greeting", "fr"),
            Train("d0000011", "ich suche schwarze schuhe", "product_search", "de"),
            Train("d0000012", "what is the best laptop backpack", "product_search", "en"),
        };
    }

    private static TrainingData Train(string idPrefix, string query, string intent, string lang) => new()
    {
        Id = Guid.Parse($"{idPrefix}-0000-0000-0000-000000000000"),
        Query = query,
        ExpectedResponse = intent == "product_search"
            ? "Return the most semantically similar products from the catalog."
            : intent == "greeting"
                ? "Greet the user and offer to help find products."
                : intent == "price_inquiry"
                    ? "Provide the price of the matching product."
                    : "Acknowledge the user politely.",
        Intent = intent,
        Language = lang,
        Embedding = null,
        CreatedAt = SeedDate
    };
}
