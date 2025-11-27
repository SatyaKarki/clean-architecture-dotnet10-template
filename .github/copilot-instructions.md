# Copilot Instructions

This repository is a project template for clean architecture with .NET 10 and Entity Framework.

## Architecture

This project follows Clean Architecture principles with the following layers. The key dependency rule is that dependencies should only point inward toward the center (Domain layer):

- **Domain**: Contains enterprise business rules, entities, and domain events. This layer has no dependencies on other layers and sits at the center of the architecture.
- **Application**: Contains application business rules, use cases, interfaces, and DTOs. Depends only on the Domain layer.
- **Infrastructure**: Contains external concerns like database access, file systems, and external services. Implements interfaces defined in the Application layer. Depends on Application and Domain layers.
- **Presentation/API**: Contains the API controllers, middleware, and presentation logic. References the Application and Infrastructure layers but never directly accesses the Domain layer except through the Application layer.

## Coding Standards

- Use C# 13 features where appropriate
- Follow .NET naming conventions (PascalCase for public members, camelCase for private fields with underscore prefix)
- Use nullable reference types
- Prefer records for DTOs and value objects
- Use async/await for all I/O operations
- Apply SOLID principles throughout the codebase

## Dependencies

- Use dependency injection for all services
- Register dependencies in the appropriate layer's extension methods
- Use interfaces for abstraction between layers

## Entity Framework

- Use Code First approach with migrations
- Configure entities using Fluent API in separate configuration classes
- Use the Repository pattern for data access
- Implement Unit of Work pattern for transaction management

## Testing

- Write unit tests for domain and application logic
- Use integration tests for infrastructure and API layers
- Follow the Arrange-Act-Assert pattern
- Use meaningful test names that describe the scenario being tested

## Error Handling

- Use custom exceptions (e.g., ValidationException, NotFoundException) for domain rule violations and validation errors
- Use Result pattern for operation outcomes when you need to return success/failure without exceptions
- Use middleware for global exception handling in the API layer
- Log errors appropriately using structured logging
