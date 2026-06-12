using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductChatbot.Domain.Entities;

namespace ProductChatbot.Infrastructure.Data.Configurations;

public class ConversationConfiguration : IEntityTypeConfiguration<Conversation>
{
    public void Configure(EntityTypeBuilder<Conversation> builder)
    {
        builder.ToTable("conversations");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.UserIdentifier).IsRequired().HasMaxLength(200);
        builder.Property(c => c.Channel).IsRequired().HasMaxLength(50);
        builder.Property(c => c.DetectedLanguage).HasMaxLength(10);
        builder.Property(c => c.Status).IsRequired().HasMaxLength(50);

        builder.HasIndex(c => c.UserIdentifier);
        builder.HasIndex(c => c.Status);

        builder.HasMany(c => c.Messages)
            .WithOne(m => m.Conversation)
            .HasForeignKey(m => m.ConversationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
