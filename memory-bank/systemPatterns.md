# System Patterns - TaskMaster Project

## Architectural Patterns

### 1. Minimal API Pattern (.NET 8)
**Context**: Backend API implementation
**Application**: Using .NET 8's minimal API approach to reduce boilerplate
**Benefits**:
- Reduced code complexity for workshop participants
- Cleaner endpoint definitions
- Built-in dependency injection
- Simplified startup configuration

**Implementation**:
```csharp
app.MapGet("/api/tasks", async (TaskDbContext db) => 
    await db.Tasks.ToListAsync());
```

### 2. Repository Pattern with Entity Framework
**Context**: Data access layer
**Application**: Abstracting database operations through EF Core
**Benefits**:
- Database agnostic implementation
- Testable data layer
- Clean separation of concerns
- Migration support

### 3. Swagger UI as Primary Interface
**Context**: Frontend/UI solution
**Application**: Using Swagger UI as the main user interface
**Benefits**:
- No separate frontend application required
- Interactive API testing directly from browser
- Automatic documentation generation from API endpoints
- Zero frontend build complexity
- Perfect for workshop/demo scenarios

**Implementation**:
- Swagger UI served at root URL "/"
- Enable "Try it out" by default
- Comprehensive endpoint documentation with examples
- Tagged endpoints for better organization

[2025-01-09 13:39:20] - Replaced React frontend architecture with Swagger UI

### 5. RESTful API Design
**Context**: API endpoint structure
**Application**: Standard HTTP verbs for CRUD operations
**Endpoints**:
- GET /api/tasks (Read all)
- POST /api/tasks (Create)
- PATCH /api/tasks/{id} (Update)
- DELETE /api/tasks/{id} (Delete)

### 6. Chicago School TDD
**Context**: Testing methodology
**Application**: State verification over interaction testing
**Process**:
1. Write test describing desired behavior
2. See test fail
3. Write minimal code to pass
4. See test pass
5. Refactor with confidence

### 7. Environment-Based Configuration
**Context**: Configuration management
**Application**: Different settings for development/production
**Implementation**:
- appsettings.json (default)
- appsettings.Development.json (local)
- appsettings.Production.json (Fly.io)

### 8. CORS Policy Pattern
**Context**: Cross-origin resource sharing
**Application**: Allowing frontend to communicate with backend
**Configuration**:
- Development: Allow localhost:3000
- Production: Allow specific domain
- Headers: Content-Type, Authorization

### 9. Error Handling Pattern
**Context**: Consistent error responses
**Application**: Standardized error format across API
**Structure**:
```json
{
  "error": {
    "code": "TASK_NOT_FOUND",
    "message": "Task with ID 123 not found",
    "timestamp": "2025-01-09T12:00:00Z"
  }
}
```

### 10. Optimistic UI Updates
**Context**: Frontend state management
**Application**: Update UI before server confirmation
**Benefits**:
- Improved perceived performance
- Better user experience
- Rollback on failure

## Design Principles Applied

### SOLID Principles
- **Single Responsibility**: Each component/endpoint has one job
- **Open/Closed**: Extensible without modification
- **Liskov Substitution**: Interfaces properly implemented
- **Interface Segregation**: Minimal, focused interfaces
- **Dependency Inversion**: Depend on abstractions

### DRY (Don't Repeat Yourself)
- Shared components for common UI elements
- Reusable API service methods
- Centralized configuration

### KISS (Keep It Simple, Stupid)
- Minimal external dependencies
- Clear, readable code
- Workshop-appropriate complexity

### YAGNI (You Aren't Gonna Need It)
- No premature optimization
- Phase-based feature addition
- Focus on core CRUD operations first

## Anti-Patterns to Avoid

1. **God Object**: Avoid components doing too much
2. **Spaghetti Code**: Maintain clear module boundaries
3. **Copy-Paste Programming**: Use proper abstraction
4. **Magic Numbers**: Use constants and configuration
5. **Premature Optimization**: Focus on working code first

---
*Last Updated: 2025-01-09 12:27 PST*
*Version: 1.0.0*

## Cloud Deployment Pattern
[2025-09-09 21:33:00] - Implemented containerized cloud deployment using Fly.io

**Pattern**: Container-based deployment with persistent storage
**Implementation**:
- Multi-stage Docker build for optimized .NET 8 deployment
- Environment-based configuration (Development vs Production)
- Persistent volume mounting for SQLite database storage
- Dynamic port configuration based on environment
- Health check endpoint for monitoring

**Key Components**:
- `Dockerfile`: Multi-stage build reducing image size from ~200MB to ~118MB
- `fly.toml`: Fly.io configuration with volume mounts and health checks
- `Program.cs`: Environment-aware Kestrel configuration
- Volume: 1GB persistent storage mounted at `/app/data`

**Benefits**:
- Zero-downtime deployments with rolling updates
- Automatic SSL/TLS termination
- Global edge network for low latency
- Persistent data storage for SQLite database
- Easy scaling and monitoring through Fly.io dashboard