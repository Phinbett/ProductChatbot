# Frontend API Configuration Guide

## Overview

The frontend communicates with the backend API using axios. The API endpoint is configured via the `VITE_API_URL` environment variable.

## Environment-Specific Configuration

### Development (Local)
**File**: `frontend/.env.development`
```
VITE_API_URL=http://localhost:8080/api
```
- Used when running `npm run dev`
- Connects to API at `http://localhost:8080/api`

### Production (Docker)
**File**: `frontend/.env.production`
```
VITE_API_URL=/api
```
- Used when running `npm run build`
- Uses relative path `/api` which is proxied by Nginx to the backend container
- This works because Nginx (running in the frontend container) forwards `/api/*` requests to the API service

### Default Fallback
**File**: `frontend/src/services/api.ts`
```typescript
const baseURL = import.meta.env.VITE_API_URL ?? 'http://localhost:8080/api';
```
- Fallback if no environment variable is set
- Updated to `8080` to match your backend port

## How It Works

### Local Development
```
Browser ? http://localhost:5173 (Vite dev server)
              ?
         reads VITE_API_URL from .env.development
              ?
         Makes requests to http://localhost:8080/api
```

### Docker Production
```
Browser ? http://localhost (Nginx)
              ?
         Nginx (frontend container)
              ?
         /api/* ? http://api:8080/api/* (proxied to backend container)
         / ? serves React static files
```

## Nginx Configuration

The `nginx.conf` file includes this proxy configuration:

```nginx
location /api/ {
    proxy_pass http://api:8080/api/;
    # ... other headers and settings
}
```

This allows the frontend to use a relative path `/api` which gets proxied to the backend service.

## Troubleshooting

### Issue: "Could not reach the server"

**If running locally (not in Docker):**
1. Make sure API is running on port 8080
2. Check `frontend/.env.development` exists with correct URL
3. Clear browser cache
4. Check browser console for CORS errors

**If running in Docker:**
1. Verify all containers are running: `docker-compose ps`
2. Check API container logs: `docker-compose logs api`
3. Check frontend container logs: `docker-compose logs frontend`
4. Verify nginx configuration: `docker-compose exec frontend cat /etc/nginx/nginx.conf`
5. Test API connectivity from frontend container:
   ```bash
   docker-compose exec frontend curl http://api:8080/swagger/index.html
   ```

### Issue: CORS Errors

The API should have CORS enabled. Check `src/ProductChatbot.API/Program.cs`:

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactApp", policy =>
    {
        policy.SetIsOriginAllowed(_ => true)  // Dev allows any origin
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

app.UseCors("ReactApp");
```

### Issue: 404 on API Routes

Make sure the API controllers are properly set up:
- ChatController: `/api/chat`
- ProductsController: `/api/products`
- TrainingController: `/api/training`

## Testing

### Test API Connectivity

```bash
# From host machine
curl http://localhost:8080/swagger/index.html

# From frontend container
docker-compose exec frontend curl http://api:8080/swagger/index.html
```

### Test Frontend to API

1. Open browser to `http://localhost`
2. Open Developer Tools (F12)
3. Go to Network tab
4. Try sending a message
5. Look for requests to `/api/chat` and verify they succeed

## Environment Variables Reference

| Variable | Default | Usage |
|----------|---------|-------|
| `VITE_API_URL` | `http://localhost:8080/api` | Full API endpoint URL or relative path |
| `VITE_APP_TITLE` | (not used) | Can be added for custom app title |

Add more as needed to `frontend/src/types` and reference in components.
