using FluentAssertions;
using ProductChatbot.Application.Services;
using Xunit;

namespace ProductChatbot.Tests.UnitTests;

public class ChatIntentTests
{
    [Theory]
    [InlineData("hi")]
    [InlineData("Hi")]
    [InlineData("hello")]
    [InlineData("hey there")]
    [InlineData("good morning")]
    [InlineData("how are you")]
    [InlineData("hello!")]
    public void Greetings_are_classified_as_greeting(string message)
    {
        ChatService.DetectIntent(message).Should().Be("greeting");
    }

    [Theory]
    [InlineData("thanks")]
    [InlineData("thank you")]
    [InlineData("thanks a lot")]
    public void Gratitude_is_classified_as_gratitude(string message)
    {
        ChatService.DetectIntent(message).Should().Be("gratitude");
    }

    [Theory]
    [InlineData("black running shoes")]
    [InlineData("red leather backpack")]
    [InlineData("wireless headphones")]
    [InlineData("hi, I want red shoes")] // greeting + product signal => still a search
    public void Product_queries_are_classified_as_product_search(string message)
    {
        ChatService.DetectIntent(message).Should().Be("product_search");
    }

    [Theory]
    [InlineData("how much is the Nike Air Max")]
    [InlineData("what is the price of the backpack")]
    public void Price_questions_are_classified_as_price_inquiry(string message)
    {
        ChatService.DetectIntent(message).Should().Be("price_inquiry");
    }
}
