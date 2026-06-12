using ProductChatbot.Domain.Interfaces;

namespace ProductChatbot.Infrastructure.NLP;

/// <summary>
/// Heuristic stop-word / diacritic based language detector for en/es/fr/de.
/// Lightweight and dependency-free — good enough for routing chatbot queries.
/// </summary>
public class LanguageDetector : ILanguageDetector
{
    private static readonly Dictionary<string, HashSet<string>> StopWords = new()
    {
        ["es"] = new(StringComparer.OrdinalIgnoreCase)
        {
            "el","la","los","las","un","una","unos","unas","de","que","y","en","por","para",
            "con","quiero","busco","necesito","zapatos","zapatillas","precio","barato","rojo",
            "negro","blanco","azul","cuero","tengo","hola","gracias","tienes","cuánto","cuesta"
        },
        ["fr"] = new(StringComparer.OrdinalIgnoreCase)
        {
            "le","la","les","un","une","des","de","du","et","en","pour","avec","je","veux",
            "cherche","besoin","chaussures","prix","pas","cher","rouge","noir","blanc","bleu",
            "cuir","bonjour","merci","avez","combien","coûte","baskets"
        },
        ["de"] = new(StringComparer.OrdinalIgnoreCase)
        {
            "der","die","das","ein","eine","und","ich","suche","brauche","schuhe","preis",
            "billig","rot","schwarz","weiß","blau","leder","hallo","danke","haben","wie","viel"
        },
        ["en"] = new(StringComparer.OrdinalIgnoreCase)
        {
            "the","a","an","and","i","want","looking","need","shoes","price","cheap","red",
            "black","white","blue","leather","hello","thanks","do","you","have","how","much"
        }
    };

    public string Detect(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return "en";

        var tokens = text.ToLowerInvariant()
            .Split(new[] { ' ', ',', '.', '!', '?', ';', ':', '\n', '\r', '\t' },
                StringSplitOptions.RemoveEmptyEntries);

        var scores = new Dictionary<string, int> { ["en"] = 0, ["es"] = 0, ["fr"] = 0, ["de"] = 0 };

        foreach (var token in tokens)
            foreach (var (lang, words) in StopWords)
                if (words.Contains(token))
                    scores[lang]++;

        // Diacritic hints
        if (text.IndexOfAny(new[] { 'ñ', '¿', '¡' }) >= 0) scores["es"] += 2;
        if (text.IndexOfAny(new[] { 'ç', 'è', 'ê', 'à', 'û' }) >= 0) scores["fr"] += 2;
        if (text.IndexOfAny(new[] { 'ä', 'ö', 'ü', 'ß' }) >= 0) scores["de"] += 2;

        var best = scores.OrderByDescending(kv => kv.Value).First();
        return best.Value == 0 ? "en" : best.Key;
    }
}
