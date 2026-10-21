# Multi-stage build for .NET 8 API

# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS builder

WORKDIR /src

# Copy solution and project files
COPY ["src/ProductChatbot.API/ProductChatbot.API.csproj", "src/ProductChatbot.API/"]
COPY ["src/ProductChatbot.Application/ProductChatbot.Application.csproj", "src/ProductChatbot.Application/"]
COPY ["src/ProductChatbot.Domain/ProductChatbot.Domain.csproj", "src/ProductChatbot.Domain/"]
COPY ["src/ProductChatbot.Infrastructure/ProductChatbot.Infrastructure.csproj", "src/ProductChatbot.Infrastructure/"]

# Restore dependencies
RUN dotnet restore "src/ProductChatbot.API/ProductChatbot.API.csproj"

# Copy all source code
COPY . .

# Build the project
RUN dotnet build "src/ProductChatbot.API/ProductChatbot.API.csproj" -c Release -o /app/build

# Publish
RUN dotnet publish "src/ProductChatbot.API/ProductChatbot.API.csproj" -c Release -o /app/publish

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0

WORKDIR /app

# Install pgvector extension for runtime (if needed)
RUN apt-get update && apt-get install -y \
    curl \
    && rm -rf /var/lib/apt/lists/*

COPY --from=builder /app/publish .

# Expose API port
EXPOSE 8080

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=40s --retries=3 \
    CMD curl -f http://localhost:8080/swagger/index.html || exit 1

# Run the application
ENTRYPOINT ["dotnet", "ProductChatbot.API.dll"]
