# Generative AI Exercise

## Prompt used
Generate a small ASP.NET Core 8 Web API scaffold for a task manager. Use controllers, Entity Framework Core with SQLite, and JWT authentication. A task has id, title, description, status, dueDate, and userId. Add CRUD endpoints and register/login endpoints. Keep controllers thin, put business logic in services, use repository interfaces, hash passwords, return suitable HTTP status codes, and include unit tests. Users must only access their own tasks. Do not add CQRS, MediatR, AutoMapper, roles, refresh tokens, Docker, or other unnecessary infrastructure.

## Representative AI output
The initial scaffold produced a `TasksController`, `TaskService`, repository interface, and EF Core repository. It also generated DTOs for create and update operations.

## How the output was validated
- Checked that passwords were hashed and never stored as plain text.
- Checked JWT issuer, audience, lifetime, signature, and signing key validation.
- Verified that controllers call services instead of using `DbContext` directly.
- Verified that every task query checks the authenticated user ID.
- Verified the HTTP verbs and main status codes.
- Added focused service and repository tests.

## Corrections and improvements
- Removed direct exposure of EF Core entities from API request models.
- Added an ownership check so one user cannot read, update, or delete another user's task.
- Replaced a plain SHA hash suggestion with salted PBKDF2 password hashing.
- Removed unnecessary abstractions and packages to keep the exercise easy to explain.
- Used SQLite in-memory for repository testing instead of mocking `DbSet`.

## Edge cases handled
- Missing or overly long task title.
- Duplicate username.
- Invalid login credentials.
- Missing task.
- Access to another user's task.
- Anonymous access to protected endpoints.
