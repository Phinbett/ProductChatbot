using ProductChatbot.Domain.Entities;

namespace ProductChatbot.Infrastructure.Data.SeedData;

public static class ProductSeeder
{
    // Fixed timestamp keeps HasData migrations deterministic (no model drift).
    private static readonly DateTime SeedDate = new(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public static Product[] GetProducts()
    {
        var products = new List<Product>
        {
            New("11111111-1111-1111-1111-111111111111", "Nike Air Max 90",
                "Classic running shoes with visible Air cushioning and durable leather upper. Perfect for daily runs and casual wear.",
                "Running Shoes", "Nike", "Black/White", "Leather/Mesh", 120.00m),
            New("22222222-2222-2222-2222-222222222222", "Adidas Ultraboost 22",
                "Responsive running shoes with energy return and breathable mesh upper. Features Boost technology for maximum comfort.",
                "Running Shoes", "Adidas", "Black", "Mesh", 180.00m),
            New("33333333-3333-3333-3333-333333333333", "Puma RS-X",
                "Chunky sneakers for casual wear with bold design and cushioning. Retro style meets modern comfort.",
                "Casual Shoes", "Puma", "White/Red", "Synthetic/Leather", 110.00m),
            New("44444444-4444-4444-4444-444444444444", "Nike Revolution 6",
                "Lightweight running shoes for daily training. Breathable mesh upper with soft foam midsole.",
                "Running Shoes", "Nike", "Blue/White", "Mesh/Foam", 65.00m),
            New("55555555-5555-5555-5555-555555555555", "Adidas Cloudfoam",
                "Comfortable casual sneakers with memory foam insole. Perfect for all-day wear.",
                "Casual Shoes", "Adidas", "Black/Gray", "Textile/Synthetic", 75.00m),
            New("66666666-6666-6666-6666-666666666666", "Apple AirPods Pro",
                "Wireless earbuds with active noise cancellation and spatial audio.",
                "Electronics", "Apple", "White", "Plastic", 249.00m),
            New("77777777-7777-7777-7777-777777777777", "Samsung Galaxy Watch",
                "Smartwatch with fitness tracking and long battery life.",
                "Electronics", "Samsung", "Black", "Aluminum", 299.00m),
            New("88888888-8888-8888-8888-888888888888", "Leather Backpack",
                "Genuine leather backpack for laptop and daily commute.",
                "Accessories", "Urban", "Brown", "Leather", 89.00m),
            New("99999999-9999-9999-9999-999999999999", "Cotton T-Shirt",
                "Premium cotton t-shirt, breathable and comfortable.",
                "Clothing", "Basic Wear", "White", "Cotton", 19.99m),
            New("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa", "Sony WH-1000XM5",
                "Premium noise-canceling headphones with exceptional sound quality.",
                "Electronics", "Sony", "Black", "Plastic/Leather", 399.00m),
            New("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb", "Under Armour Charged",
                "Running shoes with responsive cushioning and breathable upper.",
                "Running Shoes", "Under Armour", "Red/Black", "Mesh", 85.00m),
            New("cccccccc-cccc-cccc-cccc-cccccccccccc", "New Balance 574",
                "Classic sneakers with suede/mesh upper and ENCAP cushioning.",
                "Casual Shoes", "New Balance", "Gray", "Suede/Mesh", 90.00m),
            New("dddddddd-dddd-dddd-dddd-dddddddddddd", "Reebok Nano X2",
                "Cross-training shoes for gym and fitness activities.",
                "Training Shoes", "Reebok", "Black/White", "Mesh/Rubber", 130.00m),
            New("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee", "North Face Jacket",
                "Waterproof and windproof jacket for outdoor activities.",
                "Clothing", "North Face", "Blue", "Polyester", 150.00m),
            New("f1111111-1111-1111-1111-111111111111", "Levi's 501 Jeans",
                "Original fit straight-leg denim jeans, timeless and durable.",
                "Clothing", "Levi's", "Blue", "Denim", 69.50m),
            New("f2222222-2222-2222-2222-222222222222", "Ray-Ban Aviator",
                "Iconic aviator sunglasses with UV protection and metal frame.",
                "Accessories", "Ray-Ban", "Gold/Green", "Metal", 161.00m),
            New("f3333333-3333-3333-3333-333333333333", "Logitech MX Master 3S",
                "Ergonomic wireless mouse with quiet clicks and fast scrolling.",
                "Electronics", "Logitech", "Graphite", "Plastic", 99.99m),
            New("f4444444-4444-4444-4444-444444444444", "Converse Chuck Taylor",
                "Timeless canvas high-top sneakers for everyday street style.",
                "Casual Shoes", "Converse", "Black", "Canvas/Rubber", 60.00m),
            New("f5555555-5555-5555-5555-555555555555", "Asics Gel-Kayano 30",
                "Stability running shoes with gel cushioning for long-distance comfort.",
                "Running Shoes", "Asics", "White/Blue", "Mesh", 160.00m),
            New("f6666666-6666-6666-6666-666666666666", "Patagonia Fleece Hoodie",
                "Cozy recycled-polyester fleece hoodie for cold-weather layering.",
                "Clothing", "Patagonia", "Green", "Fleece", 119.00m),
            New("f7777777-7777-7777-7777-777777777777", "Garmin Forerunner 265",
                "GPS running smartwatch with AMOLED display and training metrics.",
                "Electronics", "Garmin", "Black", "Polymer", 449.00m),
            New("f8888888-8888-8888-8888-888888888888", "Herschel Duffle Bag",
                "Spacious weekender duffle bag with padded straps for travel.",
                "Accessories", "Herschel", "Navy", "Polyester", 99.00m),
            New("f9999999-9999-9999-9999-999999999999", "Timberland Premium Boots",
                "Waterproof leather work boots with rugged outsole and warm lining.",
                "Boots", "Timberland", "Wheat", "Leather", 198.00m),
        };

        return products.ToArray();
    }

    private static Product New(string id, string name, string description, string category,
        string brand, string color, string material, decimal price) => new()
    {
        Id = Guid.Parse(id),
        Name = name,
        Description = description,
        Category = category,
        Brand = brand,
        Color = color,
        Material = material,
        Price = price,
        Embedding = null, // generated & persisted at startup
        CreatedAt = SeedDate,
        UpdatedAt = SeedDate
    };
}
