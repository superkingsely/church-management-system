# Church Management System

A multi-tenant Church Management System built with **ASP.NET Core Web API (.NET 10)** and **PostgreSQL**.

The goal of this project is to provide a centralized platform where multiple churches can manage their members, users, departments, attendance, events, giving, and other church operations securely.

The system is being developed with production-level architecture, maintainability, security, and scalability in mind.

## Project Goals

- Support multiple churches on one platform.
- Allow one user to belong to multiple churches.
- Support different roles and permissions within each church.
- Maintain strict data isolation between churches.
- Provide secure authentication and authorization.
- Build a maintainable and scalable API.
- Provide a separate Blazor WebAssembly frontend using MudBlazor.

## Technology Stack

### Backend
- C#
- ASP.NET Core Web API
- .NET 10
- Entity Framework Core 10
- PostgreSQL
- Docker

### Frontend (Planned)
- Blazor WebAssembly
- MudBlazor

### API Documentation
- OpenAPI
- Scalar
- Swagger UI

## Architecture

The backend follows a layered project structure with a vertical-slice approach for organizing API features.

```text
ChurchManagementSystem/
│
├── api/
│   └── API endpoints, controllers and application startup
│
├── domain/
│   └── Entities, enums and shared domain abstractions
│
├── infrastructure/
│   └── Entity Framework Core, database context,
│       entity configurations and migrations
│
├── docs/
│   └── Technical documentation
│
├── docker-compose.yml
├── church-management-system.slnx
└── README.md
```

### Project Dependencies

```text
API
 ├── Domain
 └── Infrastructure
       └── Domain
```

The Domain project does not depend on the API or Infrastructure projects.

## Current Implementation

- [x] Initial solution and project setup.
- [x] Domain entities created.
- [x] Base entity and audit timestamp properties.
- [x] Church and user entities.
- [x] Role and user-role entities.
- [x] User-church membership entity.
- [x] Entity Framework Core configurations.
- [x] PostgreSQL database setup using Docker.
- [x] Initial database migrations.
- [x] Entity relationship configuration.
- [x] Enum-to-string database conversion.

## Planned Features

- [ ] Secure user registration and login.
- [ ] Password hashing and verification.
- [ ] JWT authentication.
- [ ] Refresh token management.
- [ ] Role-based and permission-based authorization.
- [ ] Multi-tenant authorization and data isolation.
- [ ] Church registration and management.
- [ ] Member management.
- [ ] Department management.
- [ ] Worker management.
- [ ] Attendance management.
- [ ] Event management and registration.
- [ ] Giving and financial records.
- [ ] Notifications.
- [ ] Blazor WebAssembly frontend.
- [ ] Automated tests.
- [ ] Production deployment and monitoring.

## Getting Started

### Prerequisites

Install the following:

- .NET 10 SDK
- Docker Desktop
- Git
- Visual Studio Code or Visual Studio

### Clone the Repository

```bash
git clone https://github.com/YOUR_USERNAME/church-management-system.git

cd church-management-system
```

### Start PostgreSQL

Start the database container using Docker Compose:

```bash
docker compose up -d
```

### Run the API

```bash
dotnet run --project api/api.csproj
```

### Database Migrations

To create a migration:

```bash
dotnet ef migrations add MigrationName \
  --project infrastructure/infrastructure.csproj \
  --startup-project api/api.csproj
```

To apply migrations:

```bash
dotnet ef database update \
  --project infrastructure/infrastructure.csproj \
  --startup-project api/api.csproj
```

Database connection settings must be configured securely using user secrets or environment variables. Do not commit passwords, connection strings containing credentials, or other secrets.

## Development Status

<escape>🚧</escape> This project is currently under active development. Features listed as planned have not necessarily been implemented or tested.

The architecture and documentation will evolve as development progresses.

## License

To be determined.
