using FluentValidation;
using ProductChatbot.Application.DTOs;

namespace ProductChatbot.Application.Validators;

public class ChatRequestValidator : AbstractValidator<ChatRequest>
{
    public ChatRequestValidator()
    {
        RuleFor(x => x.Message)
            .NotEmpty().WithMessage("Message is required.")
            .MaximumLength(1000).WithMessage("Message must be 1000 characters or fewer.");

        RuleFor(x => x.Limit)
            .InclusiveBetween(1, 50)
            .When(x => x.Limit.HasValue)
            .WithMessage("Limit must be between 1 and 50.");

        RuleFor(x => x.Language)
            .Must(l => string.IsNullOrEmpty(l) || l!.Length <= 10)
            .WithMessage("Language code is invalid.");
    }
}
