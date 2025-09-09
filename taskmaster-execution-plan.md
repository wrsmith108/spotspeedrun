# TaskMaster Project - Execution Plan

## Overview
This document provides a comprehensive execution strategy for implementing the TaskMaster Workshop Demo, incorporating Memory Bank setup, development environment configuration, and phased implementation with T-shirt sizing.

## Project Summary
**TaskMaster** is a full-stack task management application designed for an agentic engineering workshop:
- **Backend**: .NET 8 Minimal API with SQLite
- **Frontend**: React SPA (Plain JavaScript)
- **Deployment**: Fly.io platform
- **Methodology**: Chicago School TDD with specialized Roo modes

## Phase 0: Project Foundation [Total: 3.5 hours]

### 0.1 Memory Bank Setup [S - 1 hour]
Create the following structure at project root:
```
memory-bank/
├── productContext.md      # Project overview and goals
├── activeContext.md       # Current status and focus
├── systemPatterns.md      # Architectural patterns
├── decisionLog.md         # Decision tracking
└── progress.md           # Implementation progress
```

### 0.2 GitHub Repository Setup [S - 30 min]
1. Create new repository: `taskmaster-workshop-demo`
2. Initialize with README
3. Add .gitignore for .NET and React
4. Configure branch protection:
   - `main`: Requires PR approval, all tests passing
   - `develop`: Requires at least one review
5. Create initial branch structure

### 0.3 Development Environment Setup [M - 2 hours]
1. **Prerequisites Installation**:
   - .NET 8 SDK
   - Node.js 18+ and npm
   - Git
   - VS Code with extensions (C#, React)
   - Postman or similar API testing tool

2. **Project Structure Creation**:
   ```
   taskmaster/
   ├── src/
   │   ├── TaskMaster.Api/
   │   └── taskmaster-ui/
   ├── tests/
   │   ├── TaskMaster.Api.Tests/
   │   └── taskmaster-ui.tests/
   ├── docs/
   ├── memory-bank/
   └── .github/
       └── workflows/
   ```

## Phase 1: Backend Implementation [Total: 8 hours]

### 1.1 API Foundation [M - 2 hours]
- [ ] **[XS]** Initialize .NET 8 Minimal API project
- [ ] **[S]** Configure Entity Framework with SQLite
- [ ] **[S]** Create Task entity model
- [ ] **[XS]** Set up dependency injection
- [ ] **[S]** Configure CORS for frontend

### 1.2 TDD Implementation - Endpoints [L - 4 hours]
Following Chicago School TDD (Test → Fail → Code → Pass → Refactor):

1. **Health Check Endpoint** [XS - 30 min]
   - Test: `HealthCheck_ReturnsOk()`
   - Implement: `GET /api/health`

2. **GET /api/tasks** [S - 1 hour]
   - Test: `GetTasks_ReturnsAllTasks()`
   - Test: `GetTasks_ReturnsEmptyList_WhenNoTasks()`
   - Implement: Retrieve all tasks

3. **POST /api/tasks** [S - 1 hour]
   - Test: `CreateTask_ReturnsCreatedTask()`
   - Test: `CreateTask_ValidatesInput()`
   - Implement: Create new task

4. **PATCH /api/tasks/{id}** [S - 1 hour]
   - Test: `UpdateTask_TogglesCompletion()`
   - Test: `UpdateTask_ReturnsNotFound_WhenInvalid()`
   - Implement: Update task status

5. **DELETE /api/tasks/{id}** [S - 30 min]
   - Test: `DeleteTask_RemovesTask()`
   - Test: `DeleteTask_ReturnsNotFound_WhenInvalid()`
   - Implement: Delete task

### 1.3 Integration Testing [M - 2 hours]
- [ ] **[S]** Database integration tests
- [ ] **[S]** API endpoint integration tests
- [ ] **[XS]** Error handling verification
- [ ] **[XS]** Performance baseline tests

## Phase 2: Frontend Implementation [Total: 6 hours]

### 2.1 React Setup [S - 1 hour]
- [ ] **[XS]** Create React app (no TypeScript)
- [ ] **[XS]** Install dependencies
- [ ] **[S]** Configure API service layer
- [ ] **[XS]** Set up CSS structure

### 2.2 Component Development [L - 4 hours]
1. **App Structure** [S - 30 min]
   - App.jsx skeleton
   - State management setup
   - API service integration

2. **Header Component** [S - 30 min]
   - API status indicator
   - Title and branding

3. **AddTaskForm Component** [S - 1 hour]
   - Form validation
   - POST integration
   - Loading states

4. **TaskList Component** [M - 1.5 hours]
   - Display tasks from API
   - Empty state handling
   - Loading skeleton

5. **TaskItem Component** [S - 30 min]
   - Toggle completion (PATCH)
   - Delete functionality
   - Interaction feedback

### 2.3 Frontend Testing [S - 1 hour]
- [ ] **[S]** Component unit tests with Jest
- [ ] **[XS]** API mock testing
- [ ] **[XS]** User interaction tests

## Phase 3: Integration & Deployment [Total: 4 hours]

### 3.1 Full Stack Integration [M - 2 hours]
- [ ] **[S]** End-to-end testing setup
- [ ] **[S]** CRUD cycle verification
- [ ] **[XS]** Error handling validation
- [ ] **[XS]** Performance optimization

### 3.2 Deployment Setup [M - 2 hours]
- [ ] **[S]** Create Dockerfile
- [ ] **[S]** Configure Fly.io application
- [ ] **[XS]** Set up SQLite persistence
- [ ] **[S]** Deploy to staging
- [ ] **[XS]** Production deployment

## Quick Start Commands

### Backend
```bash
# Create and run API
dotnet new webapi -n TaskMaster.Api --use-minimal-apis
cd TaskMaster.Api
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run

# Run tests
dotnet test
```

### Frontend
```bash
# Create and run UI
npx create-react-app taskmaster-ui
cd taskmaster-ui
npm install axios
npm start

# Run tests
npm test
```

### Git Workflow
```bash
# Feature development
git checkout develop
git checkout -b feature/task-endpoints
# ... make changes ...
git add .
git commit -m "feat: implement task endpoints"
git push origin feature/task-endpoints
# Create PR to develop
```

## Success Metrics
- [ ] All unit tests passing (100% of written tests)
- [ ] API responds correctly to all CRUD operations
- [ ] UI updates reflect backend changes immediately
- [ ] Application deploys successfully to Fly.io
- [ ] Health check returns 200 in production

## Recovery Checkpoints
1. **After Memory Bank Setup**: Verify all 5 core files created
2. **After Backend API**: All endpoints return expected responses
3. **After Frontend**: UI connects to API successfully
4. **After Deployment**: Application accessible on public URL

## Next Steps
1. Switch to Code mode to implement Memory Bank
2. Set up GitHub repository
3. Begin Phase 1 backend implementation with TDD approach