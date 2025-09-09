# TaskMaster Workshop Demo - Product Context

## Project Overview
TaskMaster is a full-stack task management application designed specifically for an agentic engineering workshop. The application serves as a practical demonstration tool to help workshop participants understand and validate API implementations through a simple, intuitive interface.

## Business Goals
1. **Educational Purpose**: Provide a clear, understandable example of full-stack development
2. **Workshop Validation**: Enable participants to test their API implementations
3. **Simplicity First**: Minimize complexity while maintaining professional standards
4. **Real-World Application**: Demonstrate practical CRUD operations in a familiar context

## Target Users
- **Primary**: Workshop participants learning agentic engineering
- **Secondary**: Developers seeking a simple task management reference implementation
- **Tertiary**: Instructors demonstrating full-stack development concepts

## Core Features
1. **Task Creation**: Add new tasks with descriptive text
2. **Task Listing**: View all tasks in a clean, organized interface
3. **Task Completion**: Toggle task status between pending and completed
4. **Task Deletion**: Remove tasks from the system
5. **API Status Indicator**: Visual feedback on backend connectivity

## Technical Architecture

### Technology Stack
- **Backend**: .NET 8 Minimal API
- **Frontend**: React (Plain JavaScript - no TypeScript)
- **Database**: SQLite with Entity Framework Core
- **Deployment**: Fly.io platform
- **Testing**: xUnit (.NET), Jest (React)

### Architecture Principles
1. **Separation of Concerns**: Clear frontend/backend boundaries
2. **RESTful Design**: Standard HTTP methods for CRUD operations
3. **Stateless API**: No server-side session management
4. **Fail-Fast**: Clear error messages for debugging
5. **Desktop-First**: Optimized for 1024px+ viewports

## Project Constraints
- **Timeline**: 5-day implementation schedule
- **Complexity**: Workshop-appropriate (not production-grade)
- **Dependencies**: Minimal external libraries
- **Browser Support**: Modern browsers only (Chrome, Firefox, Edge)
- **Mobile Support**: Not required for initial version

## Success Metrics
- All CRUD operations functional
- API response time < 200ms
- UI updates reflect backend changes immediately
- Zero critical bugs in workshop demo
- Deployment successful to public URL

## Development Methodology
- **Chicago School TDD**: State verification through behavior testing
- **Multi-Agent Approach**: Different Roo modes for different tasks
- **Documentation-Driven**: Cross-linked documentation throughout
- **Continuous Integration**: Automated testing on every commit

## Risk Factors
1. **API-Frontend Integration**: CORS configuration complexity
2. **SQLite on Fly.io**: Persistent volume configuration
3. **Workshop Timeline**: Limited time for debugging
4. **Participant Skill Variance**: Wide range of experience levels

## Future Considerations
- User authentication (Phase 2)
- Task categories/tags (Phase 2)
- Due dates and priorities (Phase 2)
- Multi-user support (Phase 3)
- Mobile responsive design (Phase 3)

---
*Last Updated: 2025-01-09 12:26 PST*
*Version: 1.0.0*
*Status: Active Development*

---

## Updates

[2025-09-09 21:33:00] - Deployed to Fly.io cloud platform
- Live URL: https://taskmaster-workshop.fly.dev/
- Containerized deployment with multi-stage Docker build
- 1GB persistent volume for SQLite database storage
- Automatic SSL/TLS termination and global edge network