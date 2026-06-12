namespace ProductChatbot.Domain.Interfaces;

public interface ILanguageDetector
{
    /// <summary>Returns an ISO-639-1 language code (e.g. "en", "es", "fr").</summary>
    string Detect(string text);
}

public interface ITranslationService
{
    /// <summary>Translate the supplied text from the source language to English.</summary>
    string TranslateToEnglish(string text, string sourceLanguage);

    /// <summary>Translate English text into the target language.</summary>
    string TranslateFromEnglish(string text, string targetLanguage);
}
