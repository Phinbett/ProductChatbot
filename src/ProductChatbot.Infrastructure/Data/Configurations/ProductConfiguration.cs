using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductChatbot.Domain.Entities;
using ProductChatbot.Infrastructure.Data.SeedData;

namespace ProductChatbot.Infrastructure.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Description).HasMaxLength(2000);
        builder.Property(p => p.Category).HasMaxLength(100);
        builder.Property(p => p.Brand).HasMaxLength(100);
        builder.Property(p => p.Color).HasMaxLength(50);
        builder.Property(p => p.Material).HasMaxLength(100);
        builder.Property(p => p.Price).HasPrecision(18, 2);

        // pgvector column (nullable; populated at startup).
        builder.Property(p => p.Embedding)
            .HasColumnType(VectorConverters.ColumnType)
            .HasConversion(VectorConverters.Converter, VectorConverters.Comparer);

        builder.HasIndex(p => p.Category);
        builder.HasIndex(p => p.Brand);
        builder.HasIndex(p => p.Price);

        // Vector similarity index (cosine). Provisioned for pgvector ANN search.
        builder.HasIndex(p => p.Embedding)
            .HasMethod("ivfflat")
            .HasOperators("vector_cosine_ops");

        builder.HasData(ProductSeeder.GetProducts());
    }
}
