using Microsoft.EntityFrameworkCore;
using ProductChatbot.Domain.Entities;
using ProductChatbot.Infrastructure.Data.Configurations;

namespace ProductChatbot.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Conversation> Conversations => Set<Conversation>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<TrainingData> TrainingData => Set<TrainingData>();
    public DbSet<UserFeedback> UserFeedbacks => Set<UserFeedback>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Required PostgreSQL extensions (created by the generated migration).
        modelBuilder.HasPostgresExtension("vector");

        modelBuilder.ApplyConfiguration(new ProductConfiguration());
        modelBuilder.ApplyConfiguration(new ConversationConfiguration());
        modelBuilder.ApplyConfiguration(new MessageConfiguration());

        modelBuilder.Entity<TrainingData>(b =>
        {
            b.ToTable("training_data");
            b.HasKey(t => t.Id);
            b.Property(t => t.Query).IsRequired().HasMaxLength(1000);
            b.Property(t => t.ExpectedResponse).HasMaxLength(2000);
            b.Property(t => t.Intent).IsRequired().HasMaxLength(100);
            b.Property(t => t.Language).IsRequired().HasMaxLength(10);
            b.Property(t => t.Embedding)
                .HasColumnType(VectorConverters.ColumnType)
                .HasConversion(VectorConverters.Converter, VectorConverters.Comparer);
            b.HasIndex(t => t.Intent);
        });

        modelBuilder.Entity<UserFeedback>(b =>
        {
            b.ToTable("user_feedbacks");
            b.HasKey(f => f.Id);
            b.Property(f => f.Comment).HasMaxLength(2000);
            b.Property(f => f.Query).HasMaxLength(1000);
            b.HasIndex(f => f.ProductId);
            b.HasOne(f => f.Product)
                .WithMany(p => p.Feedbacks)
                .HasForeignKey(f => f.ProductId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
