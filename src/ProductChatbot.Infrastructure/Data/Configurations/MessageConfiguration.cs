using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductChatbot.Domain.Entities;

namespace ProductChatbot.Infrastructure.Data.Configurations;

public class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.ToTable("messages");
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Role).IsRequired().HasMaxLength(20);
        builder.Property(m => m.Content).IsRequired();
        builder.Property(m => m.OriginalLanguage).HasMaxLength(10);
        builder.Property(m => m.TranslatedContent);
        builder.Property(m => m.ProductsReturned).HasColumnType("jsonb");
        builder.Property(m => m.SimilarityScores).HasColumnType("jsonb");

        builder.Property(m => m.QueryEmbedding)
            .HasColumnType(VectorConverters.ColumnType)
            .HasConversion(VectorConverters.Converter, VectorConverters.Comparer);

        builder.HasIndex(m => m.ConversationId);
        builder.HasIndex(m => m.CreatedAt);

        builder.HasOne(m => m.ProductClicked)
            .WithMany(p => p.Messages)
            .HasForeignKey(m => m.ProductClickedId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
