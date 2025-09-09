# Docker Setup and Usage Guide for TaskMaster

## Prerequisites
- Docker Desktop 28.3.3+ (verified installed)
- 4GB+ free RAM
- 10GB+ free disk space

## Project Structure
```
taskmaster/
├── backend/
│   ├── Dockerfile         # .NET 8 multi-stage build
│   └── .dockerignore     # Backend exclusions
├── frontend/
│   ├── Dockerfile        # React/nginx multi-stage build
│   ├── nginx.conf        # Nginx configuration
│   └── .dockerignore     # Frontend exclusions
└── docker-compose.yml    # Orchestration configuration
```

## Quick Start

### 1. Build and Start All Services
```bash
# Build and start in detached mode
docker-compose up -d --build

# View logs
docker-compose logs -f
```

### 2. Access Applications
- **Frontend**: http://localhost:3000
- **Backend API**: http://localhost:5000
- **Adminer** (debug mode only): http://localhost:8080

### 3. Stop Services
```bash
# Stop all containers
docker-compose down

# Stop and remove volumes (clears database)
docker-compose down -v
```

## Development Workflow

### Building Individual Services
```bash
# Build backend only
docker-compose build backend

# Build frontend only
docker-compose build frontend
```

### Running Individual Services
```bash
# Run backend only
docker-compose up backend

# Run frontend only (requires backend)
docker-compose up frontend
```

### Debugging with Adminer
```bash
# Start with debug profile to include Adminer
docker-compose --profile debug up -d
```

## Production Deployment

### Building for Production
```bash
# Build production images
docker build -t taskmaster-backend:prod ./backend
docker build -t taskmaster-frontend:prod ./frontend
```

### Environment Variables
Configure in `docker-compose.yml`:
- `ASPNETCORE_ENVIRONMENT`: Development/Production
- `REACT_APP_API_URL`: Backend API endpoint
- `ConnectionStrings__DefaultConnection`: Database path

## Container Details

### Backend Container
- **Base Image**: mcr.microsoft.com/dotnet/sdk:8.0 (build)
- **Runtime**: mcr.microsoft.com/dotnet/aspnet:8.0
- **Port**: 5000
- **Database**: SQLite at `/app/data/taskmaster.db`
- **Health Check**: GET http://localhost:5000/health

### Frontend Container
- **Base Image**: node:20-alpine (build)
- **Runtime**: nginx:alpine
- **Port**: 3000
- **Proxy**: Routes `/api/*` to backend:5000
- **Health Check**: GET http://localhost:3000

## Troubleshooting

### Common Issues

#### Port Already in Use
```bash
# Check what's using port 3000
lsof -i :3000

# Use different ports
FRONTEND_PORT=3001 BACKEND_PORT=5001 docker-compose up
```

#### Database Persistence
```bash
# Ensure volume is mounted
docker volume ls | grep taskmaster

# Inspect volume
docker volume inspect taskmaster_backend-data
```

#### Container Health
```bash
# Check container status
docker-compose ps

# View health check logs
docker inspect taskmaster-backend | grep -A 10 Health
```

#### Rebuild After Code Changes
```bash
# Force rebuild
docker-compose up --build --force-recreate
```

## Performance Optimization

### Multi-Stage Builds
Both Dockerfiles use multi-stage builds to minimize image size:
- Backend: ~200MB (runtime only)
- Frontend: ~50MB (nginx + static files)

### Caching Strategy
- Dependencies cached in separate layers
- Source code copied last for faster rebuilds
- Use `.dockerignore` to exclude unnecessary files

### Resource Limits
Add to `docker-compose.yml` if needed:
```yaml
services:
  backend:
    deploy:
      resources:
        limits:
          cpus: '1.0'
          memory: 512M
```

## Security Considerations

### Production Checklist
- [ ] Update all environment variables
- [ ] Use secrets management for sensitive data
- [ ] Enable HTTPS in nginx configuration
- [ ] Restrict CORS to specific domains
- [ ] Remove debug endpoints
- [ ] Disable Adminer in production
- [ ] Use non-root users in containers
- [ ] Scan images for vulnerabilities

## Monitoring

### View Logs
```bash
# All services
docker-compose logs

# Specific service
docker-compose logs backend

# Follow logs
docker-compose logs -f frontend
```

### Resource Usage
```bash
# Container stats
docker stats

# Detailed inspection
docker-compose top
```

## Backup and Restore

### Database Backup
```bash
# Backup SQLite database
docker exec taskmaster-backend sqlite3 /app/data/taskmaster.db ".backup /app/data/backup.db"

# Copy backup to host
docker cp taskmaster-backend:/app/data/backup.db ./backup.db
```

### Database Restore
```bash
# Copy backup to container
docker cp ./backup.db taskmaster-backend:/app/data/backup.db

# Restore database
docker exec taskmaster-backend sqlite3 /app/data/taskmaster.db ".restore /app/data/backup.db"
```

## CI/CD Integration

### GitHub Actions Example
```yaml
- name: Build and push Docker images
  run: |
    docker build -t taskmaster-backend:${{ github.sha }} ./backend
    docker build -t taskmaster-frontend:${{ github.sha }} ./frontend
    docker push taskmaster-backend:${{ github.sha }}
    docker push taskmaster-frontend:${{ github.sha }}
```

## Next Steps
1. Initialize .NET 8 project in `/backend`
2. Create React application in `/frontend`
3. Implement API endpoints
4. Configure environment-specific settings
5. Deploy to Fly.io

---
*Last Updated: January 9, 2025*
*Docker Version: 28.3.3*