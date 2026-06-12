using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Pgvector;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ProductChatbot.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:vector", ",,");

            migrationBuilder.CreateTable(
                name: "conversations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserIdentifier = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Channel = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    DetectedLanguage = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    StartedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastActiveAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_conversations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "products",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    Category = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Brand = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Color = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Material = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Embedding = table.Column<Vector>(type: "vector(384)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_products", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "training_data",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Query = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    ExpectedResponse = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    Intent = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Language = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Embedding = table.Column<Vector>(type: "vector(384)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_training_data", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "messages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ConversationId = table.Column<Guid>(type: "uuid", nullable: false),
                    Role = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Content = table.Column<string>(type: "text", nullable: false),
                    OriginalLanguage = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    TranslatedContent = table.Column<string>(type: "text", nullable: true),
                    QueryEmbedding = table.Column<Vector>(type: "vector(384)", nullable: true),
                    ProductsReturned = table.Column<string>(type: "jsonb", nullable: true),
                    ProductClickedId = table.Column<Guid>(type: "uuid", nullable: true),
                    SimilarityScores = table.Column<string>(type: "jsonb", nullable: true),
                    ResponseTimeMs = table.Column<int>(type: "integer", nullable: true),
                    TokensUsed = table.Column<int>(type: "integer", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_messages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_messages_conversations_ConversationId",
                        column: x => x.ConversationId,
                        principalTable: "conversations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_messages_products_ProductClickedId",
                        column: x => x.ProductClickedId,
                        principalTable: "products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "user_feedbacks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MessageId = table.Column<Guid>(type: "uuid", nullable: true),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: true),
                    Rating = table.Column<int>(type: "integer", nullable: false),
                    Comment = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    Query = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    WasHelpful = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_feedbacks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_user_feedbacks_products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.InsertData(
                table: "products",
                columns: new[] { "Id", "Brand", "Category", "Color", "CreatedAt", "Description", "Embedding", "Material", "Name", "Price", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), "Nike", "Running Shoes", "Black/White", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Classic running shoes with visible Air cushioning and durable leather upper. Perfect for daily runs and casual wear.", null, "Leather/Mesh", "Nike Air Max 90", 120.00m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("22222222-2222-2222-2222-222222222222"), "Adidas", "Running Shoes", "Black", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Responsive running shoes with energy return and breathable mesh upper. Features Boost technology for maximum comfort.", null, "Mesh", "Adidas Ultraboost 22", 180.00m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("33333333-3333-3333-3333-333333333333"), "Puma", "Casual Shoes", "White/Red", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Chunky sneakers for casual wear with bold design and cushioning. Retro style meets modern comfort.", null, "Synthetic/Leather", "Puma RS-X", 110.00m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("44444444-4444-4444-4444-444444444444"), "Nike", "Running Shoes", "Blue/White", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Lightweight running shoes for daily training. Breathable mesh upper with soft foam midsole.", null, "Mesh/Foam", "Nike Revolution 6", 65.00m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("55555555-5555-5555-5555-555555555555"), "Adidas", "Casual Shoes", "Black/Gray", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Comfortable casual sneakers with memory foam insole. Perfect for all-day wear.", null, "Textile/Synthetic", "Adidas Cloudfoam", 75.00m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("66666666-6666-6666-6666-666666666666"), "Apple", "Electronics", "White", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Wireless earbuds with active noise cancellation and spatial audio.", null, "Plastic", "Apple AirPods Pro", 249.00m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("77777777-7777-7777-7777-777777777777"), "Samsung", "Electronics", "Black", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Smartwatch with fitness tracking and long battery life.", null, "Aluminum", "Samsung Galaxy Watch", 299.00m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("88888888-8888-8888-8888-888888888888"), "Urban", "Accessories", "Brown", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Genuine leather backpack for laptop and daily commute.", null, "Leather", "Leather Backpack", 89.00m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("99999999-9999-9999-9999-999999999999"), "Basic Wear", "Clothing", "White", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Premium cotton t-shirt, breathable and comfortable.", null, "Cotton", "Cotton T-Shirt", 19.99m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Sony", "Electronics", "Black", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Premium noise-canceling headphones with exceptional sound quality.", null, "Plastic/Leather", "Sony WH-1000XM5", 399.00m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Under Armour", "Running Shoes", "Red/Black", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Running shoes with responsive cushioning and breathable upper.", null, "Mesh", "Under Armour Charged", 85.00m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"), "New Balance", "Casual Shoes", "Gray", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Classic sneakers with suede/mesh upper and ENCAP cushioning.", null, "Suede/Mesh", "New Balance 574", 90.00m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"), "Reebok", "Training Shoes", "Black/White", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Cross-training shoes for gym and fitness activities.", null, "Mesh/Rubber", "Reebok Nano X2", 130.00m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"), "North Face", "Clothing", "Blue", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Waterproof and windproof jacket for outdoor activities.", null, "Polyester", "North Face Jacket", 150.00m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("f1111111-1111-1111-1111-111111111111"), "Levi's", "Clothing", "Blue", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Original fit straight-leg denim jeans, timeless and durable.", null, "Denim", "Levi's 501 Jeans", 69.50m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("f2222222-2222-2222-2222-222222222222"), "Ray-Ban", "Accessories", "Gold/Green", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Iconic aviator sunglasses with UV protection and metal frame.", null, "Metal", "Ray-Ban Aviator", 161.00m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("f3333333-3333-3333-3333-333333333333"), "Logitech", "Electronics", "Graphite", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Ergonomic wireless mouse with quiet clicks and fast scrolling.", null, "Plastic", "Logitech MX Master 3S", 99.99m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("f4444444-4444-4444-4444-444444444444"), "Converse", "Casual Shoes", "Black", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Timeless canvas high-top sneakers for everyday street style.", null, "Canvas/Rubber", "Converse Chuck Taylor", 60.00m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("f5555555-5555-5555-5555-555555555555"), "Asics", "Running Shoes", "White/Blue", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Stability running shoes with gel cushioning for long-distance comfort.", null, "Mesh", "Asics Gel-Kayano 30", 160.00m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("f6666666-6666-6666-6666-666666666666"), "Patagonia", "Clothing", "Green", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Cozy recycled-polyester fleece hoodie for cold-weather layering.", null, "Fleece", "Patagonia Fleece Hoodie", 119.00m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("f7777777-7777-7777-7777-777777777777"), "Garmin", "Electronics", "Black", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "GPS running smartwatch with AMOLED display and training metrics.", null, "Polymer", "Garmin Forerunner 265", 449.00m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("f8888888-8888-8888-8888-888888888888"), "Herschel", "Accessories", "Navy", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Spacious weekender duffle bag with padded straps for travel.", null, "Polyester", "Herschel Duffle Bag", 99.00m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("f9999999-9999-9999-9999-999999999999"), "Timberland", "Boots", "Wheat", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Waterproof leather work boots with rugged outsole and warm lining.", null, "Leather", "Timberland Premium Boots", 198.00m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_conversations_Status",
                table: "conversations",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_conversations_UserIdentifier",
                table: "conversations",
                column: "UserIdentifier");

            migrationBuilder.CreateIndex(
                name: "IX_messages_ConversationId",
                table: "messages",
                column: "ConversationId");

            migrationBuilder.CreateIndex(
                name: "IX_messages_CreatedAt",
                table: "messages",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_messages_ProductClickedId",
                table: "messages",
                column: "ProductClickedId");

            migrationBuilder.CreateIndex(
                name: "IX_products_Brand",
                table: "products",
                column: "Brand");

            migrationBuilder.CreateIndex(
                name: "IX_products_Category",
                table: "products",
                column: "Category");

            migrationBuilder.CreateIndex(
                name: "IX_products_Embedding",
                table: "products",
                column: "Embedding")
                .Annotation("Npgsql:IndexMethod", "ivfflat")
                .Annotation("Npgsql:IndexOperators", new[] { "vector_cosine_ops" });

            migrationBuilder.CreateIndex(
                name: "IX_products_Price",
                table: "products",
                column: "Price");

            migrationBuilder.CreateIndex(
                name: "IX_training_data_Intent",
                table: "training_data",
                column: "Intent");

            migrationBuilder.CreateIndex(
                name: "IX_user_feedbacks_ProductId",
                table: "user_feedbacks",
                column: "ProductId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "messages");

            migrationBuilder.DropTable(
                name: "training_data");

            migrationBuilder.DropTable(
                name: "user_feedbacks");

            migrationBuilder.DropTable(
                name: "conversations");

            migrationBuilder.DropTable(
                name: "products");
        }
    }
}
