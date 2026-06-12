namespace ProductChatbot.Domain.ValueObjects;

/// <summary>
/// Lightweight ISO-639-1 language code value object for the languages we support.
/// </summary>
public sealed record LanguageCode
{
    public static readonly LanguageCode English = new("en", "English");
    public static readonly LanguageCode Spanish = new("es", "Spanish");
    public static readonly LanguageCode French = new("fr", "French");
    public static readonly LanguageCode German = new("de", "German");
    public static readonly LanguageCode Unknown = new("en", "Unknown");

    public string Code { get; }
    public string DisplayName { get; }

    private LanguageCode(string code, string displayName)
    {
        Code = code;
        DisplayName = displayName;
    }

    private static readonly IReadOnlyDictionary<string, LanguageCode> Supported =
        new Dictionary<string, LanguageCode>(StringComparer.OrdinalIgnoreCase)
        {
            ["en"] = English,
            ["es"] = Spanish,
            ["fr"] = French,
            ["de"] = German,
        };

    public static LanguageCode FromCode(string? code)
    {
        if (string.IsNullOrWhiteSpace(code)) return Unknown;
        return Supported.TryGetValue(code, out var lang) ? lang : Unknown;
    }

    public bool IsEnglish => Code.Equals("en", StringComparison.OrdinalIgnoreCase);

    public override string ToString() => Code;
}
