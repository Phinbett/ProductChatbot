# Docker Compose Build & Run Guide

## Prerequisites
- Docker Desktop installed
- Docker Compose installed

## Build & Run the Application

### Option 1: Build and run everything in one command
```bash
docker-compose up --build
```

### Option 2: Build separately, then run
```bash
# Build images
docker-compose build

# Run containers
docker-compose up
```

### Option 3: Run in background
```bash
docker-compose up -d --build
```

## Access the Application

Once running, access:
- **Frontend**: http://localhost (or http://localhost:80)
- **Backend API**: http://localhost:8080
- **Swagger UI**: http://localhost:8080/swagger/index.html
- **PostgreSQL**: localhost:5433 (if exposed, use credentials: productLLM / Qwerty123!)

## Common Commands

### View logs
```bash
# All services
docker-compose logs -f

# Specific service
docker-compose logs -f api
docker-compose logs -f frontend
docker-compose logs -f db
```

### Stop containers
```bash
docker-compose down
```

### Stop and remove volumes (clean slate)
```bash
docker-compose down -v
```

### Rebuild specific service
```bash
docker-compose up -d --build api
docker-compose up -d --build frontend
```

### Execute commands in running containers
```bash
# Connect to database
docker-compose exec db psql -U productLLM -d product_chatbot

# Run dotnet CLI commands
docker-compose exec api dotnet ef migrations add InitialCreate
docker-compose exec api dotnet ef database update
```

## Troubleshooting

### Port already in use
Change the port mappings in `docker-compose.yml`:
```yaml
ports:
  - "8080:8080"  # Change first number to unused port
```

### Database connection issues
1. Wait for the database to be healthy:
   ```bash
   docker-compose ps
   ```
   Check the `STATUS` column shows database is healthy

2. Verify connection string in container:
   ```bash
   docker-compose logs db
   ```

### Frontend can't reach API
Ensure the nginx configuration properly proxies to the api service:
```bash
docker-compose exec frontend curl http://api:8080/swagger/index.html
```

### Clear everything and start fresh
```bash
docker-compose down -v
docker system prune -a
docker-compose up --build
```

## Environment Variables

### API (.NET)
- `ASPNETCORE_ENVIRONMENT`: Set to `Production` (modify in docker-compose.yml for Development)
- `ASPNETCORE_URLS`: http://+:8080
- `ConnectionStrings__DefaultConnection`: Database connection string

### Database
- `POSTGRES_USER`: productLLM
- `POSTGRES_PASSWORD`: Qwerty123!
- `POSTGRES_DB`: product_chatbot

### Frontend
- Built-time variables: Configure in `frontend/.env` or `frontend/.env.production`

## File Structure

```
.
??? Dockerfile                 # Backend API multi-stage build
??? Dockerfile.frontend       # Frontend with Nginx
??? docker-compose.yml        # Orchestration config
??? nginx.conf                # Nginx reverse proxy config
??? .dockerignore              # Files to exclude from Docker build
??? scripts/
?   ??? docker-init.sql       # PostgreSQL initialization
??? src/
?   ??? ProductChatbot.API/
?   ??? ProductChatbot.Application/
?   ??? ProductChatbot.Domain/
?   ??? ProductChatbot.Infrastructure/
??? frontend/
    ??? package.json
    ??? src/
```

## Production Considerations

For production deployments:

1. **Environment Variables**: Use `.env` file or secrets manager
2. **HTTPS**: Add SSL/TLS certificates to Nginx
3. **Database Backups**: Configure volume backups
4. **Resource Limits**: Add memory/CPU limits in docker-compose.yml
5. **Security**: Review environment variables, database credentials, and firewall rules
6. **Monitoring**: Integrate with monitoring solutions (Prometheus, ELK, etc.)

Example production-grade docker-compose snippet:
```yaml
api:
  deploy:
    resources:
      limits:
        cpus: '2'
        memory: 2G
      reservations:
        cpus: '1'
        memory: 1G
```
