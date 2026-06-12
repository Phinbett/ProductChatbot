using System.Linq.Expressions;
using ProductChatbot.Domain.Entities;

namespace ProductChatbot.Domain.Specifications;

/// <summary>
/// Composable predicate helpers for filtering products (used by repositories/services).
/// </summary>
public static class ProductSpecifications
{
    public static Expression<Func<Product, bool>> ByCategory(string category)
        => p => p.Category == category;

    public static Expression<Func<Product, bool>> ByBrand(string brand)
        => p => p.Brand == brand;

    public static Expression<Func<Product, bool>> PriceBetween(decimal min, decimal max)
        => p => p.Price >= min && p.Price <= max;

    public static Expression<Func<Product, bool>> WithoutEmbedding()
        => p => p.Embedding == null;

    public static Func<Product, bool> KeywordMatch(string keyword)
    {
        var k = keyword.Trim();
        return p =>
            p.Name.Contains(k, StringComparison.OrdinalIgnoreCase) ||
            p.Description.Contains(k, StringComparison.OrdinalIgnoreCase) ||
            p.Category.Contains(k, StringComparison.OrdinalIgnoreCase) ||
            p.Brand.Contains(k, StringComparison.OrdinalIgnoreCase) ||
            p.Color.Contains(k, StringComparison.OrdinalIgnoreCase) ||
            p.Material.Contains(k, StringComparison.OrdinalIgnoreCase);
    }
}
