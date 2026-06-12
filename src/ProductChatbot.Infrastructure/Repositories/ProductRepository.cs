using Microsoft.EntityFrameworkCore;
using ProductChatbot.Domain.Entities;
using ProductChatbot.Infrastructure.Data;

namespace ProductChatbot.Infrastructure.Repositories;

public interface IProductRepository : Domain.Interfaces.IRepository<Product>
{
    Task<IReadOnlyList<Product>> GetAllWithEmbeddingsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Product>> GetWithoutEmbeddingsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<string>> GetCategoriesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<string>> GetBrandsAsync(CancellationToken ct = default);
}

public class ProductRepository : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Product>> GetAllWithEmbeddingsAsync(CancellationToken ct = default)
        => await Context.Products.AsNoTracking()
            .Where(p => p.Embedding != null)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Product>> GetWithoutEmbeddingsAsync(CancellationToken ct = default)
        => await Context.Products
            .Where(p => p.Embedding == null)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<string>> GetCategoriesAsync(CancellationToken ct = default)
        => await Context.Products.AsNoTracking()
            .Select(p => p.Category).Distinct().OrderBy(c => c).ToListAsync(ct);

    public async Task<IReadOnlyList<string>> GetBrandsAsync(CancellationToken ct = default)
        => await Context.Products.AsNoTracking()
            .Select(p => p.Brand).Distinct().OrderBy(b => b).ToListAsync(ct);
}
