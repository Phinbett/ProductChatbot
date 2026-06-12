using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProductChatbot.Domain.Interfaces;
using ProductChatbot.Infrastructure.Data.SeedData;
using ProductChatbot.Infrastructure.Embedding;
using ProductChatbot.Infrastructure.NLP;
using ProductChatbot.Infrastructure.Repositories;

namespace ProductChatbot.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services, IConfiguration configuration)
    {
        var dimension = int.TryParse(configuration["EmbeddingConfig:Dimension"], out var d) ? d : 384;

        services.AddSingleton(new SimpleEmbeddingModel(dimension));
        services.AddSingleton<IEmbeddingGenerator, EmbeddingGenerator>();
        services.AddSingleton<ILanguageDetector, LanguageDetector>();
        services.AddSingleton<ITranslationService, TranslationService>();

        services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IProductRepository, ProductRepository>();

        services.AddScoped<DatabaseSeeder>();

        return services;
    }
}
