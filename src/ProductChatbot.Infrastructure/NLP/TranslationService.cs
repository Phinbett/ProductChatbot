using System.Text;
using ProductChatbot.Domain.Interfaces;

namespace ProductChatbot.Infrastructure.NLP;

/// <summary>
/// Dictionary-based translation focused on e-commerce / product-search vocabulary.
/// Translates es/fr/de queries into English so they hit the same embedding space
/// as the (English) product catalog. Dependency-free, deterministic, offline.
/// </summary>
public class TranslationService : ITranslationService
{
    // Foreign term -> English term. Multi-word phrases handled before single words.
    private static readonly Dictionary<string, Dictionary<string, string>> ToEnglish = new()
    {
        ["es"] = new(StringComparer.OrdinalIgnoreCase)
        {
            ["zapatos"] = "shoes", ["zapatillas"] = "sneakers", ["tenis"] = "sneakers",
            ["correr"] = "running", ["deportivas"] = "running", ["botas"] = "boots",
            ["rojo"] = "red", ["roja"] = "red", ["rojos"] = "red", ["rojas"] = "red",
            ["negro"] = "black", ["negra"] = "black", ["negros"] = "black", ["negras"] = "black",
            ["blanco"] = "white", ["blanca"] = "white", ["blancos"] = "white", ["blancas"] = "white",
            ["azul"] = "blue", ["azules"] = "blue",
            ["cuero"] = "leather", ["barato"] = "cheap", ["barata"] = "cheap",
            ["baratos"] = "cheap", ["baratas"] = "cheap",
            ["caro"] = "expensive", ["precio"] = "price", ["auriculares"] = "headphones",
            ["reloj"] = "watch", ["mochila"] = "backpack", ["camiseta"] = "t-shirt",
            ["chaqueta"] = "jacket", ["quiero"] = "i want", ["busco"] = "looking for",
            ["necesito"] = "i need", ["cómodo"] = "comfortable", ["comodos"] = "comfortable",
            ["hola"] = "hello", ["gracias"] = "thanks", ["cuánto"] = "how much",
            ["cuesta"] = "costs", ["mejores"] = "best", ["nuevo"] = "new"
        },
        ["fr"] = new(StringComparer.OrdinalIgnoreCase)
        {
            ["chaussures"] = "shoes", ["baskets"] = "sneakers", ["course"] = "running",
            ["bottes"] = "boots", ["rouge"] = "red", ["noir"] = "black", ["noire"] = "black",
            ["blanc"] = "white", ["blanche"] = "white", ["bleu"] = "blue", ["bleue"] = "blue",
            ["cuir"] = "leather", ["pas cher"] = "cheap", ["cher"] = "expensive",
            ["prix"] = "price", ["casque"] = "headphones", ["écouteurs"] = "earbuds",
            ["montre"] = "watch", ["sac"] = "backpack", ["sac à dos"] = "backpack",
            ["t-shirt"] = "t-shirt", ["veste"] = "jacket", ["je veux"] = "i want",
            ["je cherche"] = "looking for", ["confortable"] = "comfortable",
            ["bonjour"] = "hello", ["merci"] = "thanks", ["combien"] = "how much",
            ["coûte"] = "costs", ["meilleures"] = "best", ["meilleur"] = "best", ["nouveau"] = "new"
        },
        ["de"] = new(StringComparer.OrdinalIgnoreCase)
        {
            ["schuhe"] = "shoes", ["turnschuhe"] = "sneakers", ["laufen"] = "running",
            ["stiefel"] = "boots", ["rot"] = "red", ["schwarz"] = "black", ["weiß"] = "white",
            ["weiss"] = "white", ["blau"] = "blue", ["leder"] = "leather", ["billig"] = "cheap",
            ["teuer"] = "expensive", ["preis"] = "price", ["kopfhörer"] = "headphones",
            ["uhr"] = "watch", ["rucksack"] = "backpack", ["jacke"] = "jacket",
            ["ich suche"] = "looking for", ["ich brauche"] = "i need", ["bequem"] = "comfortable",
            ["hallo"] = "hello", ["danke"] = "thanks", ["wie viel"] = "how much", ["neu"] = "new"
        }
    };

    public string TranslateToEnglish(string text, string sourceLanguage)
    {
        if (string.IsNullOrWhiteSpace(text)) return text;
        if (string.Equals(sourceLanguage, "en", StringComparison.OrdinalIgnoreCase)) return text;
        if (!ToEnglish.TryGetValue(sourceLanguage, out var dict)) return text;

        var result = text;
        // Replace multi-word phrases first.
        foreach (var (foreign, english) in dict.OrderByDescending(k => k.Key.Length))
        {
            result = ReplaceWord(result, foreign, english);
        }
        return result;
    }

    public string TranslateFromEnglish(string text, string targetLanguage)
    {
        // For this demo the assistant composes responses in English; we expose the
        // hook but only perform a reverse lookup for a few common terms.
        if (string.IsNullOrWhiteSpace(text)) return text;
        if (string.Equals(targetLanguage, "en", StringComparison.OrdinalIgnoreCase)) return text;
        if (!ToEnglish.TryGetValue(targetLanguage, out var dict)) return text;

        var reverse = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var (foreign, english) in dict)
            reverse.TryAdd(english, foreign);

        var result = text;
        foreach (var (english, foreign) in reverse.OrderByDescending(k => k.Key.Length))
            result = ReplaceWord(result, english, foreign);
        return result;
    }

    private static string ReplaceWord(string input, string from, string to)
    {
        var idx = input.IndexOf(from, StringComparison.OrdinalIgnoreCase);
        if (idx < 0) return input;

        var sb = new StringBuilder();
        var pos = 0;
        while (idx >= 0)
        {
            var beforeOk = idx == 0 || !char.IsLetterOrDigit(input[idx - 1]);
            var afterIdx = idx + from.Length;
            var afterOk = afterIdx >= input.Length || !char.IsLetterOrDigit(input[afterIdx]);

            if (beforeOk && afterOk)
            {
                sb.Append(input, pos, idx - pos);
                sb.Append(to);
                pos = afterIdx;
            }
            else
            {
                sb.Append(input, pos, afterIdx - pos);
                pos = afterIdx;
            }
            idx = input.IndexOf(from, pos, StringComparison.OrdinalIgnoreCase);
        }
        sb.Append(input, pos, input.Length - pos);
        return sb.ToString();
    }
}
