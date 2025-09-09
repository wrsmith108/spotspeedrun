# TaskMaster Workshop Demo - Software Architecture Plan

## Executive Summary

This document outlines the software architecture for the TaskMaster Workshop Demo, a simple task management application designed for an agentic engineering workshop. The architecture prioritizes simplicity and clarity to help workshop participants understand and validate their API implementations.

## Table of Contents

1. [System Overview](#system-overview)
2. [High-Level Architecture](#high-level-architecture)
3. [Component Architecture](#component-architecture)
4. [Architectural Decision Records](#architectural-decision-records)
5. [Security Considerations](#security-considerations)
6. [Implementation Roadmap](#implementation-roadmap)

## System Overview

TaskMaster is a full-stack web application consisting of:
- **Frontend**: React-based single-page application (SPA)
- **Backend**: .NET 8 Minimal API
- **Database**: SQLite for data persistence
- **Deployment**: Fly.io platform

### Key Requirements
- CRUD operations for task management
- Real-time UI updates
- Simple, developer-friendly interface
- Workshop-appropriate complexity level
- Desktop-only support (1024px+ viewport)

## High-Level Architecture

```mermaid
graph TB
    subgraph "Client Browser"
        UI[React SPA]
    end
    
    subgraph "Fly.io Platform"
        API[.NET 8 Minimal API]
        DB[(SQLite Database)]
    end
    
    UI -->|HTTP/REST| API
    API -->|Entity Framework Core| DB
```

### Architecture Principles
1. **Simplicity First**: Minimize complexity for workshop participants
2. **Clear Separation**: Distinct frontend and backend responsibilities
3. **Stateless API**: RESTful design with no server-side session state
4. **Single Responsibility**: Each component has one clear purpose
5. **Fail Fast**: Clear error messages for debugging

## Component Architecture

### Frontend Components

```mermaid
graph TD
    App[App.jsx]
    App --> Header[Header Component]
    App --> AddTask[AddTaskForm Component]
    App --> TaskList[TaskList Component]
    TaskList --> TaskItem[TaskItem Component]
    
    App --> API[API Service Layer]
    API --> Fetch[Fetch Wrapper]
```

### Backend Components

```mermaid
graph TD
    Program[Program.cs]
    Program --> Endpoints[API Endpoints]
    Program --> Services[Services]
    Program --> Data[Data Layer]
    
    Endpoints --> TaskEndpoints[Task Endpoints]
    Services --> TaskService[Task Service]
    Data --> DbContext[TaskDbContext]
    Data --> TaskEntity[Task Entity]
```

## Architectural Decision Records

### ADR-001: Technology Stack Selection
**Status**: PENDING  
**Date**: 2025-01-09

#### Decision
- Backend: .NET 8 with Minimal APIs
- Frontend: React with plain JavaScript (no TypeScript)
- Database: SQLite with Entity Framework Core
- Deployment: Fly.io

#### Rationale
- .NET 8 Minimal APIs reduce boilerplate for workshop participants
- React without TypeScript lowers the learning curve
- SQLite requires no separate database server
- Fly.io provides simple deployment with minimal configuration

#### Consequences
- Simplified development experience
- Limited scalability (acceptable for workshop)
- No type safety in frontend (acceptable for demo)

---

### ADR-002: API Architecture
**Status**: PENDING  
**Date**: 2025-01-09

#### Decision
RESTful API design with the following endpoints:
```
GET    /api/tasks       - Retrieve all tasks
POST   /api/tasks       - Create a new task
PATCH  /api/tasks/{id}  - Update task (completion status)
DELETE /api/tasks/{id}  - Delete a task
GET    /api/health      - Health check endpoint
```

#### Rationale
- REST is widely understood by developers
- Simple CRUD operations map directly to HTTP verbs
- Health endpoint enables monitoring and UI connection status

#### Consequences
- Clear, predictable API structure
- Easy to test with tools like Postman
- No real-time updates (polling or manual refresh required)

---

### ADR-003: Data Model and Storage Strategy
**Status**: PENDING  
**Date**: 2025-01-09

#### Decision
Single `Task` entity with SQLite storage:

```csharp
public class Task
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string? Description { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; }
}
```

Database location: `app.db` in application root

#### Rationale
- Minimal data model reduces complexity
- SQLite file-based storage simplifies deployment
- No relationships or complex queries needed

#### Consequences
- Easy to understand and implement
- Limited to single-server deployment
- Database migrations are straightforward

---

### ADR-004: Frontend Architecture Patterns
**Status**: PENDING  
**Date**: 2025-01-09

#### Decision
- Single component file architecture (`App.jsx`)
- Functional components with React Hooks
- Direct API calls using native `fetch()`
- Inline styles or single CSS file

#### Rationale
- Single file reduces context switching for workshop
- Hooks are modern React standard
- Native fetch avoids additional dependencies
- Simple styling approach

#### Consequences
- All logic visible in one place
- Limited code organization (acceptable for demo)
- No component reusability (not needed for scope)

---

### ADR-005: State Management Approach
**Status**: PENDING  
**Date**: 2025-01-09

#### Decision
Local component state using React's `useState` hook:
- `tasks` array for task list
- `loading` boolean for API operations
- `error` string for error messages
- `apiConnected` boolean for connection status

#### Rationale
- Built-in React state management is sufficient
- No need for Redux/Context for simple app
- Direct and easy to understand

#### Consequences
- Simple state updates
- No global state management
- Potential prop drilling (minimal in single component)

---

### ADR-006: Error Handling and Logging Strategy
**Status**: PENDING  
**Date**: 2025-01-09

#### Decision
Frontend error handling:
- Try-catch blocks around API calls
- User-friendly error messages
- Console logging for debugging

Backend error handling:
- Global exception middleware
- Structured error responses
- Console logging (ILogger)

#### Rationale
- Simple error handling aids debugging
- Console logs help workshop participants
- Consistent error format across API

#### Consequences
- Clear error visibility
- Easy debugging during workshop
- No production-grade logging (acceptable)

---

### ADR-007: Deployment Architecture for Fly.io
**Status**: PENDING  
**Date**: 2025-01-09

#### Decision
Single container deployment:
- Dockerfile with multi-stage build
- Static React files served by .NET
- SQLite database in persistent volume
- Single Fly.io app instance

```dockerfile
# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
# ... build steps ...

# Runtime stage  
FROM mcr.microsoft.com/dotnet/aspnet:8.0
# ... runtime configuration ...
```

#### Rationale
- Single container simplifies deployment
- Persistent volume preserves SQLite data
- Fly.io handles SSL and load balancing

#### Consequences
- Simple deployment process
- Limited to single region initially
- Automatic HTTPS termination

## Security Considerations

### Workshop Environment Security
1. **CORS Configuration**: Allow localhost origins for development
2. **Input Validation**: Basic validation on title/description length
3. **SQL Injection**: Prevented by Entity Framework parameterization
4. **No Authentication**: Acceptable for workshop demo
5. **Rate Limiting**: Not implemented (workshop scope)

### Production Considerations (Not Implemented)
- Authentication/Authorization
- HTTPS enforcement (handled by Fly.io)
- Input sanitization
- Rate limiting
- API versioning

## Implementation Roadmap

### Phase 1: Backend Development
1. Initialize .NET 8 Minimal API project
2. Set up SQLite with Entity Framework Core
3. Implement Task entity and DbContext
4. Create CRUD endpoints
5. Add error handling middleware
6. Implement health check endpoint

### Phase 2: Frontend Development
1. Create React app structure
2. Implement App.jsx with all components
3. Add API service layer
4. Implement UI components per design brief
5. Add error handling and loading states
6. Style according to design specifications

### Phase 3: Integration
1. Connect frontend to backend
2. Test all CRUD operations
3. Verify error handling
4. Ensure UI updates properly

### Phase 4: Deployment
1. Create Dockerfile
2. Configure Fly.io application
3. Set up persistent volume for SQLite
4. Deploy and test in production

## Conclusion

This architecture provides a simple, understandable foundation for the TaskMaster Workshop Demo. All architectural decisions prioritize clarity and ease of implementation while maintaining enough structure to demonstrate real-world patterns. The pending ADRs can be approved and implemented sequentially as the project progresses.