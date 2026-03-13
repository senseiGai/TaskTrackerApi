# Task Tracker API

A distributed task management microservice built with ASP.NET Core 8.0 Web API.

## Project Structure

```
TaskTrackerApi/
├── TaskTrackerApi.sln
├── Dockerfile
├── docker-compose.yml
├── IntegrationPattern.txt
├── .gitignore
└── TaskTrackerApi/
    ├── Program.cs
    ├── TaskTrackerApi.csproj
    ├── appsettings.json
    ├── Controllers/
    │   └── TasksController.cs
    ├── Models/
    │   ├── BaseTask.cs
    │   ├── BugReportTask.cs
    │   ├── FeatureRequestTask.cs
    │   └── Dtos.cs
    ├── Repositories/
    │   ├── ITaskRepository.cs
    │   └── InMemoryTaskRepository.cs
    └── Services/
        └── TaskFilterService.cs
```

## Features

- Abstract base class `BaseTask` with encapsulated `Id` and `CreatedAt` properties
- Two derived task types: `BugReportTask` and `FeatureRequestTask`
- Event-driven architecture with `OnTaskCompleted` delegate and event
- LINQ-based filtering via static `TaskFilterService`
- RESTful API with Swagger documentation
- Dependency Injection with `ITaskRepository`
- In-memory data storage
- Docker support with multi-stage build

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/tasks` | Retrieve all tasks |
| POST | `/api/tasks/bug` | Create a new bug report |
| POST | `/api/tasks/feature` | Create a new feature request |
| PUT | `/api/tasks/{id}/complete` | Mark a task as completed |
| GET | `/api/tasks/filter/high-severity-bugs` | Get incomplete high-severity bugs |
| GET | `/api/tasks/filter/total-estimated-hours` | Get total estimated hours for incomplete features |

## Running Locally

```bash
cd TaskTrackerApi
dotnet run --project TaskTrackerApi
```

The API will be available at `http://localhost:5000`. Swagger UI is accessible at `http://localhost:5000/swagger`.

## Running with Docker

```bash
docker-compose up --build
```

The API will be available at `http://localhost:5000`.

## Request Examples

### Create a Bug Report
```json
POST /api/tasks/bug
{
  "title": "Login page crashes on mobile",
  "severityLevel": "High"
}
```

### Create a Feature Request
```json
POST /api/tasks/feature
{
  "title": "Add dark mode support",
  "estimatedHours": 16.5
}
```

### Complete a Task
```
PUT /api/tasks/{id}/complete
```

## Technologies

- .NET 8.0
- ASP.NET Core Web API
- Swagger / OpenAPI
- Docker

## Integration Pattern

See `IntegrationPattern.txt` for a description of the recommended asynchronous integration approach using RabbitMQ for a future NotificationService.