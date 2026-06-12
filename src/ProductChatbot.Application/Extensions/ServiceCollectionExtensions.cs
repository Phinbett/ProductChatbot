using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using ProductChatbot.Application.Mappings;
using ProductChatbot.Application.Services;
using ProductChatbot.Application.Validators;

namespace ProductChatbot.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(MappingProfile).Assembly);
        services.AddValidatorsFromAssemblyContaining<ChatRequestValidator>();

        services.AddScoped<IProductSearchService, ProductSearchService>();
        services.AddScoped<IChatService, ChatService>();
        services.AddScoped<ITrainingService, TrainingService>();

        return services;
    }
}
