# TaskMaster Workshop Demo

A simple task management API built with .NET 8 Minimal APIs, designed for workshop demonstrations. This project uses Swagger UI as its primary frontend interface, allowing interactive API testing without a separate UI application.

## Features

- ✅ Full CRUD operations for task management
- ✅ SQLite database with Entity Framework Core
- ✅ Interactive Swagger UI at root URL
- ✅ Docker containerization ready
- ✅ Health check endpoint for monitoring
- ✅ CORS enabled for cross-origin requests

## Technology Stack

- **Backend**: .NET 8 Minimal API
- **Database**: SQLite with Entity Framework Core
- **API Documentation**: Swagger/OpenAPI with Swashbuckle
- **Frontend**: Swagger UI (interactive API testing)
- **Containerization**: Docker
- **Deployment Target**: Fly.io

## Getting Started

### Prerequisites

- .NET 8 SDK
- Docker (optional, for containerized deployment)

### Running Locally

1. Clone the repository:
```bash
git clone https://github.com/yourusername/taskmaster-workshop-demo.git
cd taskmaster-workshop-demo
```

2. Navigate to the backend directory:
```bash
cd backend
```

3. Restore dependencies:
```bash
dotnet restore
```

4. Run the application:
```bash
dotnet run
```

5. Open your browser and navigate to:
   - Swagger UI: http://localhost:5000
   - Health Check: http://localhost:5000/health

### Using the API

The Swagger UI interface provides interactive documentation for all endpoints:

#### Available Endpoints

- **GET /health** - Check API health status
- **GET /api/tasks** - Retrieve all tasks
- **GET /api/tasks/{id}** - Get a specific task by ID
- **POST /api/tasks** - Create a new task
- **PATCH /api/tasks/{id}** - Update an existing task
- **DELETE /api/tasks/{id}** - Delete a task

#### Example Task Object

```json
{
  "id": 1,
  "title": "Complete workshop demo",
  "description": "Build and test the TaskMaster API",
  "isCompleted": false,
  "createdAt": "2025-01-09T20:30:00Z"
}
```

### Running with Docker

1. Build the Docker image:
```bash
docker build -t taskmaster-api ./backend
```

2. Run the container:
```bash
docker run -p 8080:8080 taskmaster-api
```

3. Access Swagger UI at http://localhost:8080

### Using Docker Compose

```bash
docker-compose up
```

This will start the backend API with all necessary configurations.

## Project Structure

```
taskmaster-workshop-demo/
├── backend/
│   ├── Program.cs           # Main API implementation
│   ├── TaskMaster.csproj    # Project configuration
│   ├── Dockerfile           # Container configuration
│   └── tasks.db             # SQLite database (auto-created)
├── memory-bank/             # Project documentation and tracking
│   ├── productContext.md    # Project overview
│   ├── activeContext.md     # Current status
│   ├── systemPatterns.md    # Architecture patterns
│   ├── decisionLog.md       # Decision tracking
│   └── progress.md          # Implementation progress
├── docker-compose.yml       # Multi-container orchestration
└── README.md               # This file
```

## Development Workflow

### Test-Driven Development (TDD)

This project follows Chicago School TDD methodology:
1. Write a test
2. See it fail
3. Write code to make it pass
4. Refactor
5. Repeat

### Branching Strategy

- `main` - Production-ready code
- `develop` - Integration branch
- `feature/*` - Feature branches

## API Documentation

Swagger UI provides comprehensive API documentation with:
- Interactive endpoint testing
- Request/response examples
- Model schemas
- Authentication headers (if configured)

Access the full documentation by running the application and navigating to the root URL.

## Workshop Usage

This demo is designed for teaching:
- RESTful API design principles
- .NET 8 Minimal APIs
- Entity Framework Core with SQLite
- Swagger/OpenAPI documentation
- Docker containerization
- Modern development practices

## Memory Bank

The project includes a Memory Bank system for tracking:
- Product context and goals
- Active development status
- System patterns and architecture
- Decision log
- Progress tracking

See the `memory-bank/` directory for detailed project documentation.

## Contributing

This is a workshop demo project. Feel free to fork and experiment!

## License

MIT License - See LICENSE file for details

## Contact

For workshop inquiries: workshop@taskmaster.demo