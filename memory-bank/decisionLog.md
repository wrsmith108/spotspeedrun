# Decision Log - TaskMaster Project

## Overview
This document tracks significant architectural and implementation decisions made throughout the TaskMaster project development. Each entry includes the decision, rationale, and implications.

## Decisions

### [2025-01-09 12:20:00] - Development Approach Selection
**Decision**: Use Chicago School TDD with multi-agent Roo modes
**Rationale**: 
- TDD ensures code quality and test coverage from the start
- Multi-agent approach allows specialized focus for different tasks
- Chicago School (state testing) is simpler for workshop participants
**Implications**: 
- Need to write tests before implementation
- Different Roo modes for different phases
- Focus on behavior verification over mocks

### [2025-01-09 12:23:00] - Memory Bank Implementation
**Decision**: Create Memory Bank at project root before any development
**Rationale**:
- Maintains context across different Roo modes
- Provides persistent project state
- Enables recovery from system failures
**Implications**:
- All modes must read/update Memory Bank
- Regular updates required during significant changes
- Recovery procedures documented

### [2025-01-09 12:23:00] - Development Priority Order
**Decision**: Prioritize development environment setup before coding
**Rationale**:
- User specifically requested this approach
- Ensures all tools ready before implementation
- Reduces setup friction during development
**Implications**:
- Day 1 focused entirely on setup
- Backend development delayed to Day 2
- All developers can start with same environment

### [2025-01-09 12:24:00] - Task Estimation Method
**Decision**: Use T-shirt sizing for all task estimations
**Rationale**:
- Provides quick, relative sizing
- Easy to understand for all stakeholders
- Flexible enough for workshop timeline
**Implications**:
- XS: < 30 minutes
- S: 30 min - 1 hour
- M: 1-3 hours
- L: 3-6 hours
- XL: > 6 hours (must decompose)

### [2025-01-09 12:24:00] - Repository Structure
**Decision**: Create single monorepo for frontend and backend
**Rationale**:
- Simpler for workshop participants
- Easier dependency management
- Single deployment pipeline
**Implications**:
- Shared tooling configuration
- Unified CI/CD pipeline
- Careful folder structure needed

### [2025-01-09 12:25:00] - Branching Strategy
**Decision**: Use Git Flow with develop and feature branches
**Rationale**:
- Clear separation of stable/development code
- Supports parallel feature development
- Industry standard approach
**Implications**:
- main branch always deployable
- develop for integration
- feature branches for individual work
- PR reviews required

## Pending Decisions

### Repository Naming
**Options**:
1. taskmaster-workshop-demo
2. taskmaster-demo
3. taskmaster
**Considerations**: Balance clarity with simplicity

### Docker Usage
**Options**:
1. Include from start
2. Add during deployment phase only
3. Skip entirely for simplicity
**Considerations**: Workshop complexity vs deployment ease

### CORS Configuration Strategy
**Options**:
1. Wide open for development
2. Strict from the start
3. Environment-based configuration
**Considerations**: Development ease vs security best practices

### SQLite Persistence on Fly.io
**Options**:
1. Persistent volume mounting
2. Backup to S3
3. Accept data loss on restart
**Considerations**: Workshop needs vs production standards

## Decision Review Schedule
- Daily: Quick review during standup
- Weekly: Formal review of pending decisions
- Post-workshop: Retrospective on all decisions

---
### [2025-01-09 12:34:00] - Docker Containerization Implementation
**Decision**: Implement Docker containerization for the entire TaskMaster application
**Rationale**:
- Ensures consistent development and production environments
- Simplifies deployment process to Fly.io
- Provides isolated environments for backend and frontend
- Enables easy local development with docker-compose
**Implications**:
- Multi-stage builds for optimized container sizes
- .NET 8 SDK for build, ASP.NET runtime for production
- Node.js for React build, nginx for static file serving
- docker-compose orchestration for local development
- Health checks implemented for monitoring
- Persistent volume mounting for SQLite database

*Last Updated: 2025-01-09 12:28 PST*
*Next Review: End of Day 1*

[2025-01-09 13:38:15] - Architectural Decision: Swagger UI as Primary Frontend
Decision: Replace React/TypeScript/Node.js frontend with Swagger UI as the primary user interface
Rationale: 
- Eliminates frontend build complexity and dependencies
- Provides immediate interactive API testing capabilities
- Reduces deployment complexity to single backend service
- Perfect for workshop/demo scenarios where API interaction is the focus
- Swagger UI automatically updates with API changes
Implementation: Enhanced Program.cs to enable Swagger UI in all environments, set as root route, added comprehensive endpoint documentation

## Fly.io Deployment Decision
[2025-09-09 21:32:00] - Deployed TaskMaster API to Fly.io cloud platform

**Decision**: Deploy the TaskMaster application to Fly.io
**Rationale**: 
- Fly.io provides excellent support for containerized applications
- Simple deployment process with fly CLI
- Built-in support for persistent volumes for SQLite database
- Free tier available for small applications
- Global edge network for low latency

**Implementation Details**:
- Created Dockerfile with multi-stage build for optimized .NET 8 deployment
- Configured fly.toml with appropriate settings for web service
- Added 1GB persistent volume mounted at /app/data for SQLite persistence
- Fixed port configuration issue by updating Program.cs to listen on port 8080 in production
- Application accessible at: https://taskmaster-workshop.fly.dev/

**Challenges Resolved**:
- Initial .NET SDK version mismatch (project was targeting .NET 9.0, changed to 8.0)
- Port configuration issue (app was hardcoded to listen on localhost:5123, updated to listen on all interfaces on port 8080 in production)