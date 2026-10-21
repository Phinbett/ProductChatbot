using Microsoft.EntityFrameworkCore;
using ProductChatbot.API.Middleware;
using ProductChatbot.Application.Extensions;
using ProductChatbot.Infrastructure.Data;
using ProductChatbot.Infrastructure.Data.SeedData;
using ProductChatbot.Infrastructure.Extensions;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, cfg) => cfg
    .ReadFrom.Configuration(ctx.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/chatbot-.log", rollingInterval: RollingInterval.Day));

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Product Chatbot API", Version = "v1" });
});

// EF Core + Npgsql + pgvector
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        npgsql => npgsql.UseVector()));

builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddApplicationServices();

builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactApp", policy =>
    {
        if (builder.Environment.IsDevelopment())
        {
            // In development allow any origin (covers the Vite dev server on :5173 as well as
            // IDE browser-preview proxies that use a random 127.0.0.1:<port> origin).
            policy.SetIsOriginAllowed(_ => true)
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        }
        else
        {
            policy.WithOrigins("http://localhost:5173", "http://localhost:3000")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        }
    });
});

var app = builder.Build();

// Apply migrations + seed data automatically on startup.
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var dbContext = services.GetRequiredService<AppDbContext>();
    try
    {
        dbContext.Database.Migrate();
        Console.WriteLine("\u2705 Database migrations applied successfully");

        var seeder = services.GetRequiredService<DatabaseSeeder>();
        await seeder.SeedAsync();
        Console.WriteLine("\u2705 Database seeding completed");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\u274C Error applying migrations/seed: {ex.Message}");
        throw;
    }
}

// Configure pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<PerformanceMiddleware>();

app.UseCors("ReactApp");
app.UseAuthorization();
app.MapControllers();

app.Lifetime.ApplicationStarted.Register(() =>
{
    Console.WriteLine("=".PadRight(60, '='));
    Console.WriteLine("\U0001F680 Product Chatbot API Started");
    Console.WriteLine($"\U0001F4C5 Started at: {DateTime.Now}");
    Console.WriteLine("\U0001F4DA Swagger: /swagger");
    Console.WriteLine($"\U0001F5C4\uFE0F Database: {builder.Configuration.GetConnectionString("DefaultConnection")}");
    Console.WriteLine("=".PadRight(60, '='));

    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (db.Database.CanConnect())
    {
        var productCount = db.Products.Count();
        Console.WriteLine($"\u2705 Database connected. Products: {productCount}");
        if (productCount > 0)
            Console.WriteLine($"\U0001F4E6 Sample product: {db.Products.First().Name}");
    }
    else
    {
        Console.WriteLine("\u274C Database connection failed!");
    }
});

app.Run();

// Exposed for WebApplicationFactory integration tests.
public partial class Program { }

//# Build and run everything
//docker-compose up --build

//# Access the app
//# Frontend: http://localhost
//# API: http://localhost:8080
//# Swagger: http://localhost:8080/swagger/index.html
