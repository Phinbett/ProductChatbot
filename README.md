# Product Search Chatbot

An LLM-style, **production-ready** product search chatbot built with a clean-architecture
**.NET 8 Web API** (Entity Framework Core + PostgreSQL + **pgvector**) and a modern
**React + TypeScript + Tailwind CSS** frontend.

It generates vector embeddings **without any external API**, performs semantic / hybrid
search with cosine similarity, supports **multi-language** queries (English, Spanish,
French, German), and ships with automatic EF Core migrations and data seeding.

---

## Features

- **Semantic + hybrid search** — deterministic 384-dim embeddings (feature hashing) combined
  with keyword matching, weighted by config.
- **Multi-language** — heuristic language detection + dictionary translation of queries to
  English so they hit the same embedding space as the catalog.
- **EF Core + pgvector** — `vector(384)` columns, ivfflat cosine index, automatic migrations
  and seeding on startup.
- **Clean architecture** — Domain / Application / Infrastructure / API layers.
- **Debug endpoints** — inspect embeddings, similarity scores, and vector stats.
- **React UI** — chat interface showing product cards with **match percentages**, detected
  language, and response time.

## Solution structure

```
ProductChatbot (LLMBot)
├── src/
│   ├── ProductChatbot.Domain/          # Entities, value objects, interfaces, specifications
│   ├── ProductChatbot.Infrastructure/  # EF Core DbContext, configs, seeders, repos, embeddings, NLP
│   ├── ProductChatbot.Application/      # Services, DTOs, AutoMapper profiles, validators
│   ├── ProductChatbot.API/             # Controllers, middleware, Program.cs
│   └── ProductChatbot.Tests/           # Unit + integration tests (xUnit)
├── frontend/                           # React + TS + Tailwind (Vite)
├── scripts/                            # SQL + PowerShell helpers
├── docker-compose.yml                  # PostgreSQL + pgvector
├── README.md
└── SETUP.md
```

## Tech stack

| Layer     | Tech |
|-----------|------|
| Backend   | .NET 8, EF Core 8, Npgsql, Pgvector, AutoMapper, FluentValidation, Serilog, Swagger |
| Database  | PostgreSQL 16 + pgvector |
| Frontend  | React 18, TypeScript, Vite, Tailwind CSS, Axios, lucide-react |
| Tests     | xUnit, FluentAssertions |

## API endpoints

| Method | Route | Description |
|--------|-------|-------------|
| POST   | `/api/chat` | Send a message, get reply + ranked products |
| GET    | `/api/chat/conversations/{id}` | Fetch a conversation with messages |
| GET    | `/api/products` | List all products |
| GET    | `/api/products/{id}` | Get a product |
| GET    | `/api/products/search?q=&limit=` | Hybrid semantic search |
| GET    | `/api/products/categories` · `/brands` | Distinct facets |
| POST   | `/api/training/feedback` | Submit feedback |
| POST   | `/api/training/example` | Add a training example |
| GET    | `/api/training/stats` | Feedback / training stats |
| GET    | `/api/debug/embeddings/{productId}` | Embedding preview + norm |
| GET    | `/api/debug/similarity?query=` | Top-5 similarity scores |
| GET    | `/api/debug/vector-stats` | Vector statistics |

Swagger UI: `http://localhost:5080/swagger`.
#Screenshot: `docs/Screenshot.png`

## Quick start

See **[SETUP.md](./SETUP.md)** for full instructions. TL;DR:

```bash
docker-compose up -d                      # PostgreSQL + pgvector on host port 5433
cd src/ProductChatbot.API && dotnet run --urls "http://localhost:5080"
cd frontend && npm install && npm run dev # http://localhost:5173
```

> Ports: the API runs on **5080** (Windows reserves 5000) and the database is published on
> host port **5433** (to avoid clashing with a locally-installed PostgreSQL on 5432). The
> frontend reads the API URL from `frontend/.env`.

## Design decisions & notes

These pragmatic choices keep the solution robust and immediately runnable:

- **Embeddings are generated at startup, not in `HasData`.** Products are seeded via EF Core
  `HasData()` (scalar fields, deterministic timestamps so migrations don't drift). Because
  embeddings are computed values, the `vector(384)` column is **nullable** and a runtime
  `DatabaseSeeder` fills embeddings (and seeds conversations / training data / feedback)
  right after `Database.Migrate()`. This keeps migrations small and deterministic.
- **Search runs in-memory** over the catalog using cosine similarity (+ keyword score). The
  pgvector column and ivfflat cosine index are still provisioned (demonstrating pgvector and
  enabling future ANN/SQL-side search); in-memory ranking is exact and fast for this dataset.
- **No external AI APIs.** `SimpleEmbeddingModel` uses the hashing trick over word
  unigrams/bigrams + character trigrams, producing L2-normalized vectors.
- **Embedding values are mapped** `float[] <-> Pgvector.Vector` via an EF value converter.

## Tests

```bash
dotnet test
```
14 tests covering the embedding model, language detection, translation, and search ranking.
