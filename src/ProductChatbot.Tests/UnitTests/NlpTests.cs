using FluentAssertions;
using ProductChatbot.Infrastructure.NLP;
using Xunit;

namespace ProductChatbot.Tests.UnitTests;

public class NlpTests
{
    private readonly LanguageDetector _detector = new();
    private readonly TranslationService _translation = new();

    [Theory]
    [InlineData("I am looking for black running shoes", "en")]
    [InlineData("Quiero zapatos rojos baratos", "es")]
    [InlineData("Je cherche des chaussures de course", "fr")]
    [InlineData("Ich suche schwarze Schuhe", "de")]
    public void Detect_identifies_language(string text, string expected)
    {
        _detector.Detect(text).Should().Be(expected);
    }

    [Fact]
    public void TranslateToEnglish_maps_spanish_product_terms()
    {
        var result = _translation.TranslateToEnglish("zapatos rojos de cuero", "es");
        result.Should().Contain("shoes");
        result.Should().Contain("red");
        result.Should().Contain("leather");
    }

    [Fact]
    public void TranslateToEnglish_maps_french_product_terms()
    {
        var result = _translation.TranslateToEnglish("chaussures noir", "fr");
        result.Should().Contain("shoes");
        result.Should().Contain("black");
    }

    [Fact]
    public void TranslateToEnglish_is_noop_for_english()
    {
        const string text = "black running shoes";
        _translation.TranslateToEnglish(text, "en").Should().Be(text);
    }
}
