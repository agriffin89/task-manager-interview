# Task Manager Technical Exercise

A deliberately simple full-stack task manager built for the .NET technical interview exercise.

## User story
As a registered user, I want to log in and manage my tasks so that I can keep track of what I need to complete.

## Stack
- .NET 8 Web API
- Entity Framework Core + SQLite
- JWT authentication
- Angular 18 standalone components
- xUnit, Moq, and SQLite in-memory tests

## Architecture
`API -> Application services -> Repository interfaces -> Infrastructure repositories -> SQLite`

Projects:
- `TaskManager.Domain`: entities and enum
- `TaskManager.Application`: services, DTOs, and interfaces
- `TaskManager.Infrastructure`: EF Core, repositories, and password hashing
- `TaskManager.Api`: controllers, JWT, Swagger, DI, and seed data
- `TaskManager.Tests`: focused service and repository tests
- `frontend`: Angular UI

## Demo credentials
- Username: `demo`
- Password: `Demo123!`

## Run the backend
Requires .NET 8 SDK.
```bash
dotnet restore
dotnet run --project backend/TaskManager.Api
```
Swagger: `http://localhost:5050/swagger`

## Run the frontend
Requires Node.js 20+.
```bash
cd frontend
npm install
npm start
```
UI: `http://localhost:4200`

## Run tests
```bash
dotnet test
```

## API endpoints
Authentication:
- `POST /api/auth/register`
- `POST /api/auth/login`
- `GET /api/auth/public`
- `GET /api/auth/protected`

Tasks (JWT required):
- `GET /api/tasks`
- `GET /api/tasks/{id}`
- `POST /api/tasks`
- `PUT /api/tasks/{id}`
- `DELETE /api/tasks/{id}`

## Intentional scope decisions
The project avoids CQRS, MediatR, AutoMapper, Redux, Docker, refresh tokens, roles, pagination, and other production-level additions. The goal is to demonstrate clean separation, basic SQL persistence, authentication, CRUD, Angular integration, and tests without unnecessary complexity.
