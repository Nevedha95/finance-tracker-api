# Finance Tracker REST API

A RESTful API built with ASP.NET Core 8 following Clean Architecture principles.

## Tech Stack
- ASP.NET Core 8 Web API
- Clean Architecture (4 layers)
- JWT Authentication + BCrypt password hashing
- Entity Framework Core + SQL Server
- xUnit + Moq unit tests
- Swagger/OpenAPI documentation

## Architecture
- **DomainEntities** — pure C# entities, no dependencies
- **Application** — interfaces, services, DTOs, business logic
- **Data** — repositories, EF Core, migrations
- **API** — controllers, middleware, JWT, dependency injection

## Features
- User registration and login with JWT authentication
- Expense CRUD with soft delete pattern
- Category management with system and user categories
- Global exception middleware returning ProblemDetails
- Repository pattern with clean separation of concerns
- Unit tests covering success, NotFoundException, and ForbiddenException scenarios
