# Setup Guide

## Prerequisites

- **.NET 8 SDK** (or newer SDK that can target net8.0)
- **Node.js 18+** and npm
- **PostgreSQL 15+ with pgvector** — easiest via **Docker Desktop**

```bash
dotnet --version   # 8.x or newer
node --version     # 18+
docker --version   # optional, recommended
```

---

## Option A — Quick start with Docker (recommended)

```bash
# From the project root (LLMBot)

# 1. Start PostgreSQL + pgvector (creates DB "product_chatbot" and user "productLLM")
#    Published on host port 5433 to avoid clashing with a local PostgreSQL on 5432.
docker-compose up -d

# 2. Wait ~10s for the DB to become healthy
#    (Windows PowerShell: Start-Sleep -Seconds 10)

# 3. Run the backend — migrations + seeding happen automatically on startup
cd src/ProductChatbot.API
dotnet restore
dotnet run --urls "http://localhost:5080"   # 5000 is reserved by Windows

# 4. In another terminal, start the frontend
cd frontend
npm install
npm run dev        # http://localhost:5173
```

Open:
- **App:** http://localhost:5173
- **Swagger:** http://localhost:5080/swagger

---

## Option B — Manual PostgreSQL

```bash
# 1. Install PostgreSQL 15+ and the pgvector extension.

# 2. Create the database, role and extensions:
psql -U postgres -f scripts/setup-database.sql

# 3. Apply migrations (or just run the API, which migrates automatically):
cd src/ProductChatbot.API
dotnet ef database update          # requires: dotnet tool install --global dotnet-ef

# 4. Run backend + frontend (same as Option A steps 3-4).
```

The connection string lives in `src/ProductChatbot.API/appsettings.json`:

```
Host=localhost;Port=5433;Database=product_chatbot;Username=productLLM;Password=Qwerty123!
```

> The Docker DB is published on **5433**. If you instead use a local PostgreSQL on the
> default 5432, change `Port=5433` back to `Port=5432` in
> `src/ProductChatbot.API/appsettings.json` and update `frontend/.env` if needed.

---

## Creating / re-creating the migration

An `InitialCreate` migration is already included. To recreate it:

```bash
cd <project root>
dotnet ef migrations add InitialCreate \
  --project src/ProductChatbot.Infrastructure \
  --startup-project src/ProductChatbot.API \
  --output-dir Data/Migrations

# or use the helper
./scripts/migrate-database.ps1
```

A design-time factory (`AppDbContextFactory`) lets EF build the context without a live
database connection.

---

## Verify the installation

```bash
# Tables
psql -U productLLM -d product_chatbot -c "\dt"

# Seeded products (expect 22)
psql -U productLLM -d product_chatbot -c "SELECT COUNT(*) FROM products;"

# Products with embeddings (populated on first API run)
psql -U productLLM -d product_chatbot -c "SELECT COUNT(*) FROM products WHERE \"Embedding\" IS NOT NULL;"

# Or use the helper script
./scripts/seed-test-data.ps1
```

Try the debug + search endpoints:

```bash
curl "http://localhost:5080/api/debug/vector-stats"
curl "http://localhost:5080/api/products/search?q=black%20running%20shoes&limit=5"

# Multi-language chat
curl -X POST http://localhost:5080/api/chat -H "Content-Type: application/json" \
  -d '{ "message": "zapatos rojos baratos" }'
curl -X POST http://localhost:5080/api/chat -H "Content-Type: application/json" \
  -d '{ "message": "je cherche des chaussures de course" }'
```

---

## Run the tests

```bash
dotnet test
```

---

## Troubleshooting

- **Cannot connect to DB on startup** — ensure `docker-compose up -d` finished and the
  container is healthy (`docker ps`), or that local PostgreSQL is running on port 5432.
- **`dotnet ef` not found** — `dotnet tool install --global dotnet-ef`.
- **CORS errors in the browser** — the API allows `http://localhost:5173` and `:3000`.
  Make sure the frontend runs on one of those ports.
- **`Failed to bind to address http://localhost:5000` (SocketException 10013)** — port 5000 is
  reserved on Windows. Use `--urls "http://localhost:5080"` (already the default in these docs).
- **`password authentication failed` against the DB** — a local PostgreSQL may be occupying
  port 5432; the compose file therefore publishes on 5433. Ensure the connection string uses
  `Port=5433` (Docker) or stop the conflicting local instance.
- **pgvector extension missing (manual install)** — install pgvector for your PostgreSQL,
  then re-run `scripts/setup-database.sql`.
