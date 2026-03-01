# Copilot Instructions for MarkItDown API

## Overview

This document defines the coding standards, architecture patterns, and best practices for the MarkItDown API project. All contributors and AI assistants must follow these guidelines without exception.

## Language Requirements

- **All documentation** (classes, methods, functions, comments, XML docs) **must be written in English**
- This is a non-negotiable requirement

## Architecture

### Clean Architecture

The solution follows Clean Architecture with the following layers:

```
MarkItDownAPI/
├── src/
│   ├── MarkItDownAPI.Domain/           # Entities, Value Objects, Domain Events
│   ├── MarkItDownAPI.Application/      # Use Cases, CQRS, Validators, Interfaces
│   ├── MarkItDownAPI.Infrastructure/   # External Services, Python Integration
│   └── MarkItDownAPI.Api/              # Controllers, Middleware, Configuration
└── tests/
    ├── MarkItDownAPI.UnitTests/        # Unit tests
    └── MarkItDownAPI.IntegrationTests/ # Integration tests
```

### CQRS Pattern

All operations must follow the Command Query Responsibility Segregation pattern:

- **Commands**: Modify state (e.g., `ConvertFileCommand`)
- **Queries**: Read data (e.g., `GetSupportedFormatsQuery`)
- **Handlers**: Process commands/queries (e.g., `ConvertFileCommandHandler`)

**File Organization:**
```
Application/
├── Commands/
│   ├── ConvertFile/
│   │   ├── ConvertFileCommand.cs
│   │   ├── ConvertFileCommandHandler.cs
│   │   └── ConvertFileCommandValidator.cs
│   └── ConvertUrl/
│       ├── ConvertUrlCommand.cs
│       ├── ConvertUrlCommandHandler.cs
│       └── ConvertUrlCommandValidator.cs
├── Queries/
│   ├── GetSupportedFormats/
│   │   ├── GetSupportedFormatsQuery.cs
│   │   ├── GetSupportedFormatsQueryHandler.cs
│   │   └── GetSupportedFormatsResponse.cs
│   └── HealthCheck/
│       ├── HealthCheckQuery.cs
│       ├── HealthCheckQueryHandler.cs
│       └── HealthCheckResponse.cs
└── Common/
    ├── Interfaces/
    ├── Behaviors/
    └── Exceptions/
```

## Validation

- **FluentValidation** must be used for all Command and Query validation
- Validators must be in separate files alongside their Command/Query
- Use `AbstractValidator<T>` base class
- Include meaningful error messages

Example:
```csharp
public class ConvertFileCommandValidator : AbstractValidator<ConvertFileCommand>
{
    public ConvertFileCommandValidator()
    {
        RuleFor(x => x.File)
            .NotNull()
            .WithMessage("File is required");
            
        RuleFor(x => x.FileName)
            .NotEmpty()
            .WithMessage("File name cannot be empty");
    }
}
```

## Controllers

- **NO business logic in controllers**
- Controllers only:
  - Accept HTTP requests
  - Validate input format
  - Dispatch to MediatR
  - Return HTTP responses
- Use `[ProducesResponseType]` attributes for all endpoints

## Logging

### Serilog Configuration

- Full structured logging throughout the application
- Use correlation IDs for request tracing
- Log levels:
  - `Debug`: Detailed diagnostic information
  - `Information`: General flow of the application
  - `Warning`: Abnormal or unexpected events
  - `Error`: Errors and exceptions
  - `Fatal`: Critical failures

### Logging Principles

1. **Traceability**: Every request must be traceable from start to finish
2. **Correlation**: Use `ILogger<T>` with structured logging
3. **Context**: Include relevant context in log messages
4. **No sensitive data**: Never log passwords, API keys, or PII

Example:
```csharp
_logger.LogInformation(
    "Converting file {FileName} with size {FileSize} bytes",
    command.FileName,
    command.FileSize);
```

## Documentation

### API Documentation

- Use **Scalar** for OpenAPI documentation
- All endpoints must have:
  - Summary description
  - Parameter descriptions
  - Response type documentation
  - Example requests/responses

### Code Documentation

- XML documentation for all public classes and methods
- Use `<summary>`, `<param>`, `<returns>`, `<exception>` tags
- Document non-obvious implementation details

## Testing

### Unit Tests

- Test all handlers, validators, and services
- Use xUnit as the test framework
- Use Moq for mocking
- Follow AAA pattern (Arrange, Act, Assert)
- Naming convention: `MethodName_Scenario_ExpectedResult`

### Integration Tests

- Test API endpoints end-to-end
- Use `WebApplicationFactory<T>`
- Test happy paths and error scenarios

## Code Quality

### Class Size Limit

- Maximum **300 lines** per class
- If a class exceeds this limit:
  1. Evaluate if it can be refactored
  2. If legitimate reasons exist to keep it large, document why in a comment at the top of the class

### Single Responsibility

- Each class should have one clear responsibility
- If a class does too much, split it

### Code Optimization

- Write only necessary code
- Remove unused code (verify before deletion)
- Avoid premature optimization
- Use appropriate data structures

## Version Control

### CHANGELOG

- Maintain `CHANGELOG.md` following [Keep a Changelog](https://keepachangelog.com/) format
- Document all:
  - New features
  - Bug fixes
  - Breaking changes
  - Deprecations

### Commit Messages

- Use conventional commits format
- Be descriptive and concise

## Dependencies

### Required NuGet Packages

- `MediatR` - CQRS implementation
- `FluentValidation` - Input validation
- `Serilog` - Structured logging
- `Scalar.AspNetCore` - API documentation
- `pythonnet` - Python integration
- `xUnit` - Unit testing
- `Moq` - Mocking framework

## Summary Checklist

Before submitting any code:

- [ ] All documentation is in English
- [ ] Follows Clean Architecture layers
- [ ] Uses CQRS pattern with separate files
- [ ] FluentValidation for all commands/queries
- [ ] No business logic in controllers
- [ ] Comprehensive Serilog logging
- [ ] Unit tests for new functionality
- [ ] Classes under 300 lines (or documented why)
- [ ] CHANGELOG updated
- [ ] Code is optimized and unused code removed
