# Clean Architecture .NET 10 Template

A production-ready Clean Architecture template for building enterprise-grade .NET 10 Web APIs. This template demonstrates best practices for building scalable, maintainable, and testable applications using Domain-Driven Design (DDD) principles.

## 🏗️ Architecture Overview

This solution follows Clean Architecture principles with the following layers:

```
┌─────────────────────────────────────────────────────────────┐
│                        WebApi                               │
│              (Controllers, Middleware, Filters)             │
├─────────────────────────────────────────────────────────────┤
│                      Infrastructure                         │
│          (EF Core, Repositories, External Services)         │
├─────────────────────────────────────────────────────────────┤
│                       Application                           │
│            (Use Cases, DTOs, CQRS, Validators)              │
├─────────────────────────────────────────────────────────────┤
│                         Domain                              │
│         (Entities, Value Objects, Domain Events)            │
└─────────────────────────────────────────────────────────────┘
```

### Layer Responsibilities

- **Domain**: Core business logic, entities, value objects, domain events, and exceptions. No external dependencies.
- **Application**: Use cases (commands/queries), DTOs, validation, and business logic orchestration using MediatR and CQRS pattern.
- **Infrastructure**: Data access (Entity Framework Core), repository implementations, external service integrations.
- **WebApi**: REST API controllers, middleware, filters, and API configuration.

## 🚀 Features

- ✅ **.NET 10** - Latest .NET version
- ✅ **Clean Architecture** - Well-structured, maintainable codebase
- ✅ **CQRS Pattern** - Separation of commands and queries using MediatR
- ✅ **Entity Framework Core** - SQL Server database support
- ✅ **FluentValidation** - Request validation
- ✅ **Serilog** - Structured logging
- ✅ **Swagger/OpenAPI** - API documentation
- ✅ **Domain-Driven Design** - Entities, Value Objects, Domain Events
- ✅ **Repository Pattern** - Data access abstraction
- ✅ **Unit of Work** - Transaction management
- ✅ **Global Exception Handling** - Consistent error responses
- ✅ **Health Checks** - Application health monitoring
- ✅ **CORS** - Cross-Origin Resource Sharing support
- ✅ **Docker Support** - Containerization ready
- ✅ **Unit & Integration Tests** - Comprehensive test coverage

## 📁 Solution Structure

```
├── src/
│   ├── CleanArchitecture.Domain/           # Core domain layer
│   │   ├── Common/                         # Base classes (BaseEntity, ValueObject)
│   │   ├── Entities/                       # Domain entities (Product, Category)
│   │   ├── Enums/                          # Domain enumerations
│   │   ├── Events/                         # Domain events
│   │   ├── Exceptions/                     # Domain exceptions
│   │   └── ValueObjects/                   # Value objects (Money)
│   │
│   ├── CleanArchitecture.Application/      # Application layer
│   │   ├── Common/
│   │   │   ├── Behaviors/                  # MediatR pipeline behaviors
│   │   │   ├── Interfaces/                 # Repository & service interfaces
│   │   │   └── Models/                     # Common DTOs and models
│   │   └── Products/                       # Product feature
│   │       ├── Commands/                   # Create, Update, Delete
│   │       └── Queries/                    # GetProducts, GetProductById
│   │
│   ├── CleanArchitecture.Infrastructure/   # Infrastructure layer
│   │   ├── Data/                           # EF Core DbContext
│   │   │   └── Configurations/             # Entity configurations
│   │   ├── Repositories/                   # Repository implementations
│   │   └── Services/                       # External service implementations
│   │
│   └── CleanArchitecture.WebApi/           # Presentation layer
│       ├── Controllers/                    # API controllers
│       ├── Middleware/                     # Exception handling middleware
│       └── Extensions/                     # Service extensions
│
├── tests/
│   ├── CleanArchitecture.Domain.UnitTests/
│   ├── CleanArchitecture.Application.UnitTests/
│   └── CleanArchitecture.Infrastructure.IntegrationTests/
│
├── Dockerfile
├── docker-compose.yml
└── CleanArchitecture.sln
```

## 🏁 Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker](https://www.docker.com/) (optional, for containerization)
- [SQL Server](https://www.microsoft.com/sql-server) (or use Docker)

### Running Locally

1. **Clone the repository**
   ```bash
   git clone https://github.com/your-repo/clean-architecture-dotnet10-template.git
   cd clean-architecture-dotnet10-template
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Build the solution**
   ```bash
   dotnet build
   ```

4. **Run the application**
   ```bash
   dotnet run --project src/CleanArchitecture.WebApi
   ```

5. **Access the API**
   - Swagger UI: `https://localhost:5001` or `http://localhost:5000`
   - Health Check: `https://localhost:5001/health`

### Running with Docker

```bash
docker-compose up -d
```

Access the API at `http://localhost:8080`

### Running Tests

```bash
dotnet test
```

## 📚 API Endpoints

### Products

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/products` | Get all products (paginated) |
| GET | `/api/products/{id}` | Get product by ID |
| POST | `/api/products` | Create a new product |
| PUT | `/api/products/{id}` | Update an existing product |
| DELETE | `/api/products/{id}` | Delete a product |

### Health

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/health` | Application health status |

## 🔧 Configuration

### Database Connection

Configure the database connection in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=CleanArchitectureDb;User Id=sa;Password=YourPassword;TrustServerCertificate=True"
  }
}
```

If no connection string is provided, the application uses an in-memory database for development.

### Logging

Serilog is configured in `appsettings.json`:

```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning"
      }
    },
    "WriteTo": [
      { "Name": "Console" },
      { "Name": "File", "Args": { "path": "logs/log-.txt" } }
    ]
  }
}
```

## 🧪 Testing

The solution includes three test projects:

- **Domain.UnitTests**: Tests for domain entities and value objects
- **Application.UnitTests**: Tests for command/query handlers and validators
- **Infrastructure.IntegrationTests**: Tests for repositories using in-memory database

### Test Libraries Used

- xUnit
- FluentAssertions
- Moq
- Microsoft.EntityFrameworkCore.InMemory

## 🐳 Docker

### Build the image

```bash
docker build -t clean-architecture-api .
```

### Run with Docker Compose

```bash
docker-compose up -d
```

This starts:
- API on port 8080
- SQL Server on port 1433

## 📝 Best Practices Implemented

1. **Dependency Injection** - All dependencies are injected via constructor
2. **Async/Await** - All I/O operations are async
3. **Cancellation Tokens** - Support for request cancellation
4. **Validation** - Input validation using FluentValidation
5. **Error Handling** - Global exception handling middleware
6. **Logging** - Structured logging with Serilog
7. **SOLID Principles** - Single responsibility, dependency inversion
8. **Domain Events** - For cross-cutting concerns
9. **Value Objects** - For domain concepts (e.g., Money)
10. **Repository Pattern** - Data access abstraction

## 📄 License

This project is licensed under the MIT License.

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.
